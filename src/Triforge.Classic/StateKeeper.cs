using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Triforge.Classic;

/// <summary>Not a part of the game's state: made from it, or the same all along (a picture worked out, what is outside the game).</summary>
[AttributeUsage(AttributeTargets.Field)]
public sealed class UnkeptAttribute : Attribute;

/// <summary>A thing of the cartridge that a state names rather than holds.</summary>
public interface INamedThing { string KeptName { get; } }

/// <summary>
/// All that a game made of objects is at a moment, as bytes, and back: every object that can be reached from its roots, field by field. The objects there
/// since the game was made are filled again where they are; the others are made anew. What never changes (what the static read-only fields hold) is named,
/// not written. A field gone or new since the bytes were made is let be.
/// </summary>
public sealed class StateKeeper
{
    private enum Kind : byte { Bool = 1, Byte, SByte, Short, UShort, Int, UInt, Long, ULong, Float, Double, Char, Struct, Nullable, Ref }
    private enum Made : byte { Known = 1, Text, Array, List, Queue, Set, Map, Delegate, Named, Boxed, Object, OfType }

    private sealed class Plan
    {
        public required Type Type;
        public required Field[] Fields;
    }

    private sealed class Field
    {
        public required string Name;
        public required Kind Kind;
        public required Type Type;
        public FieldInfo? Info;       // null: no such field any more, what the bytes say is passed over
    }

    private readonly Assembly _assembly;
    private readonly string _space;
    private readonly (string Name, object Root)[] _roots;
    private readonly Dictionary<object, (string Path, bool Fixed)> _known = new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<string, object> _byPath = new();
    private readonly FieldInfo[] _statics;
    private readonly Dictionary<Type, Plan> _plans = new();
    private readonly Func<Type, string, object> _named;

    /// <param name="space">the namespace the game's own types are in</param>
    /// <param name="roots">where to begin; the game's own static fields are roots too</param>
    /// <param name="named">makes a thing again from its name (<see cref="INamedThing"/>)</param>
    /// <param name="mutable">objects in static read-only fields that change all the same</param>
    public StateKeeper(Assembly assembly, string space, (string Name, object Root)[] roots, Func<Type, string, object> named, params (string Name, object Root)[] mutable)
    {
        (_assembly, _space, _named, _roots) = (assembly, space, named, [.. roots, .. mutable]);
        var statics = new List<FieldInfo>();
        foreach (var (name, root) in _roots) Learn(root, name, false);
        foreach (var type in assembly.GetTypes())
        {
            if (type.Namespace == null || type.Namespace != space && !type.Namespace.StartsWith(space + ".") || type.ContainsGenericParameters) continue;
            foreach (var f in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                if (f.IsLiteral || f.IsDefined(typeof(UnkeptAttribute)) || f.Name.Contains('<') && !f.Name.EndsWith("k__BackingField")) continue;
                if (!f.IsInitOnly) { statics.Add(f); continue; }
                if (f.GetValue(null) is { } v && !_known.ContainsKey(v)) Learn(v, $"{type.FullName}.{f.Name}", true);
            }
        }
        _statics = statics.OrderBy(f => f.DeclaringType!.FullName + "." + f.Name, StringComparer.Ordinal).ToArray();
    }

    // The objects there from the start, each by the way that leads to it.
    private void Learn(object from, string path, bool same)
    {
        var line = new Queue<(object, string)>();
        line.Enqueue((from, path));
        while (line.Count > 0)
        {
            var (o, at) = line.Dequeue();
            var type = o.GetType();
            if (o is string or Type or INamedThing or Delegate || type.IsPrimitive || type.IsEnum || _known.ContainsKey(o)) continue;
            if (!type.IsValueType)
            {
                _known[o] = (at, same);
                _byPath[at] = o;
            }
            if (o is Array a)
            {
                if (Plain(type.GetElementType()!)) continue;
                int n = 0;
                foreach (var e in a) { if (e != null) line.Enqueue((e, $"{at}[{n}]")); n++; }
            }
            else if (o is IEnumerable all && Gathers(type) is not Made.Object)
            {
                if (type.GetGenericArguments().All(Plain)) continue;
                int n = 0;
                foreach (var e in all) line.Enqueue((e, $"{at}[{n++}]"));
            }
            else
                foreach (var f in PlanOf(type).Fields)
                    if (f.Kind is Kind.Ref or Kind.Struct or Kind.Nullable && f.Info!.GetValue(o) is { } v && !Plain(v.GetType())) line.Enqueue((v, $"{at}.{f.Name}"));
        }
    }

    // ---- types

    private static readonly Dictionary<Type, bool> s_plain = new();

    // No object in it: an array of it is its bytes.
    private static bool Plain(Type t)
    {
        if (t.IsPrimitive || t.IsEnum) return true;
        if (!t.IsValueType) return false;
        if (!s_plain.TryGetValue(t, out bool plain))
            s_plain[t] = plain = t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).All(f => Plain(f.FieldType));
        return plain;
    }

    private static Kind KindOf(Type t)
    {
        if (t.IsEnum) t = Enum.GetUnderlyingType(t);
        if (Nullable.GetUnderlyingType(t) != null) return Kind.Nullable;
        return Type.GetTypeCode(t) switch
        {
            TypeCode.Boolean => Kind.Bool, TypeCode.Byte => Kind.Byte, TypeCode.SByte => Kind.SByte, TypeCode.Int16 => Kind.Short, TypeCode.UInt16 => Kind.UShort, TypeCode.Int32 => Kind.Int, TypeCode.UInt32 => Kind.UInt,
            TypeCode.Int64 => Kind.Long, TypeCode.UInt64 => Kind.ULong, TypeCode.Single => Kind.Float, TypeCode.Double => Kind.Double, TypeCode.Char => Kind.Char, _ => t.IsValueType ? Kind.Struct : Kind.Ref,
        };
    }

    private static Made Gathers(Type t)
    {
        if (!t.IsGenericType) return Made.Object;
        var d = t.GetGenericTypeDefinition();
        return d == typeof(List<>) ? Made.List : d == typeof(Queue<>) ? Made.Queue : d == typeof(HashSet<>) ? Made.Set : d == typeof(Dictionary<,>) ? Made.Map : Made.Object;
    }

    private Plan PlanOf(Type type)
    {
        if (_plans.TryGetValue(type, out var plan)) return plan;
        var fields = new List<Field>();
        for (var t = type; t != null && t != typeof(object) && t != typeof(ValueType); t = t.BaseType)
            foreach (var f in t.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                if (!f.IsDefined(typeof(UnkeptAttribute)) && !f.FieldType.IsPointer)
                    fields.Add(new Field { Name = $"{t.Name}.{f.Name}", Kind = KindOf(f.FieldType), Type = f.FieldType, Info = f });
        return _plans[type] = new Plan { Type = type, Fields = fields.OrderBy(f => f.Name, StringComparer.Ordinal).ToArray() };
    }

    private static readonly Type[] s_open = [typeof(List<>), typeof(Queue<>), typeof(HashSet<>), typeof(Dictionary<,>), typeof(Nullable<>), typeof(System.Collections.Immutable.ImmutableArray<>),
        typeof(Action<>), typeof(Action<,>), typeof(Action<,,>), typeof(Func<>), typeof(Func<,>), typeof(Func<,,>), typeof(ValueTuple<,>), typeof(ValueTuple<,,>), typeof(ValueTuple<,,,>), typeof(KeyValuePair<,>)];

    // A type's name without its library's: the game is in one of its own on a computer, in the app's on a phone.
    private static string NameOf(Type t)
    {
        if (t.IsArray) return NameOf(t.GetElementType()!) + "[]";
        if (t.IsGenericType) return $"{t.GetGenericTypeDefinition().FullName}<{string.Join(";", t.GetGenericArguments().Select(NameOf))}>";
        return t.FullName!;
    }

    private Type TypeOf(string name)
    {
        if (name.EndsWith("[]")) return TypeOf(name[..^2]).MakeArrayType();
        int at = name.IndexOf('<', name.Contains('`') ? name.IndexOf('`') : name.Length);
        if (at > 0 && name[^1] == '>')
        {
            var parts = new List<string>();
            int depth = 0, from = at + 1;
            for (int i = at + 1; i < name.Length; i++)
            {
                if (name[i] == '<' && i > 0 && char.IsDigit(name[i - 1])) depth++;
                else if (name[i] == '>' && depth > 0 && (i + 1 == name.Length || name[i + 1] is ';' or '>' or '[')) depth--;
                else if (depth == 0 && (name[i] == ';' || i == name.Length - 1)) { parts.Add(name[from..i]); from = i + 1; }
            }
            string open = name[..at];
            var type = s_open.FirstOrDefault(t => t.FullName == open) ?? _assembly.GetType(open) ?? throw new InvalidDataException($"No type {open}.");
            return type.MakeGenericType(parts.Select(TypeOf).ToArray());
        }
        return _assembly.GetType(name) ?? typeof(object).Assembly.GetType(name) ?? typeof(StateKeeper).Assembly.GetType(name) ?? throw new InvalidDataException($"No type {name}.");
    }

    private static readonly MethodInfo s_bytes = typeof(StateKeeper).GetMethod(nameof(BytesOf), BindingFlags.NonPublic | BindingFlags.Static)!;
    private delegate Span<byte> AsBytes(Array a);
    private static readonly Dictionary<Type, AsBytes> s_asBytes = new();
    private static Span<byte> BytesOf<T>(Array a) where T : struct => MemoryMarshal.AsBytes(((T[])a).AsSpan());

    private static Span<byte> Raw(Array a)
    {
        var e = a.GetType().GetElementType()!;
        if (a is byte[] b) return b;
        if (!s_asBytes.TryGetValue(e, out var f))
            s_asBytes[e] = f = s_bytes.MakeGenericMethod(e).CreateDelegate<AsBytes>();
        return f(a);
    }

    // ---- taking

    private sealed class Writer
    {
        public readonly MemoryStream Stream = new();
        public readonly BinaryWriter To;
        public readonly Dictionary<object, int> Ids = new(ReferenceEqualityComparer.Instance);
        public readonly Dictionary<string, int> Texts = new();
        public readonly Dictionary<Type, int> Types = new();
        public readonly Queue<object> Line = new();
        public Writer() => To = new(Stream, Encoding.UTF8);
    }

    private const int Mark = 0x31534654;     // "TFS1"

    public byte[] Take()
    {
        var w = new Writer();
        w.To.Write(Mark);
        w.To.Write(_roots.Length);
        foreach (var (_, root) in _roots) Refer(w, root);
        w.To.Write(_statics.Length);
        foreach (var f in _statics)
        {
            w.To.Write(f.DeclaringType!.FullName + "." + f.Name);
            Say(w, new Field { Name = "", Kind = KindOf(f.FieldType), Type = f.FieldType });
            Put(w, KindOf(f.FieldType), f.FieldType, f.GetValue(null));
        }
        while (w.Line.Count > 0) Contents(w, w.Line.Dequeue());
        w.To.Flush();
        return w.Stream.ToArray();
    }

    // A type, with its fields the first time.
    private void Refer(Writer w, Type type)
    {
        if (w.Types.TryGetValue(type, out int id)) { w.To.Write7BitEncodedInt(id); return; }
        w.Types[type] = id = w.Types.Count + 1;
        w.To.Write7BitEncodedInt(id);
        w.To.Write(NameOf(type));
        bool plan = !type.IsArray && !type.IsPrimitive && !type.IsEnum && Gathers(type) == Made.Object && !typeof(Delegate).IsAssignableFrom(type) && !typeof(INamedThing).IsAssignableFrom(type) && Nullable.GetUnderlyingType(type) == null && type != typeof(string) && type != typeof(object) && !type.IsInterface;
        w.To.Write(plan);
        if (!plan)
        {
            var parts = PartsOf(type);
            w.To.Write((byte)parts.Length);
            foreach (var part in parts) Say(w, new Field { Name = "", Kind = KindOf(part), Type = part });
            return;
        }
        var fields = PlanOf(type).Fields;
        w.To.Write7BitEncodedInt(fields.Length);
        foreach (var f in fields) { w.To.Write(f.Name); Say(w, f); }
    }

    // What an array or a list holds.
    private static Type[] PartsOf(Type type) => type.IsArray ? [type.GetElementType()!] : Gathers(type) != Made.Object ? type.GetGenericArguments() : [];

    private void Say(Writer w, Field f)
    {
        w.To.Write((byte)f.Kind);
        if (f.Kind == Kind.Struct) Refer(w, f.Type);
        if (f.Kind == Kind.Nullable)
        {
            var t = Nullable.GetUnderlyingType(f.Type)!;
            Say(w, new Field { Name = "", Kind = KindOf(t), Type = t });
        }
    }

    private void Put(Writer w, Kind kind, Type type, object? v)
    {
        var to = w.To;
        switch (kind)
        {
            case Kind.Bool: to.Write((bool)v!); break;
            case Kind.Byte: to.Write((byte)v!); break;
            case Kind.SByte: to.Write((sbyte)v!); break;
            case Kind.Short: to.Write((short)v!); break;
            case Kind.UShort: to.Write((ushort)v!); break;
            case Kind.Int: to.Write((int)v!); break;
            case Kind.UInt: to.Write((uint)v!); break;
            case Kind.Long: to.Write((long)v!); break;
            case Kind.ULong: to.Write((ulong)v!); break;
            case Kind.Float: to.Write((float)v!); break;
            case Kind.Double: to.Write((double)v!); break;
            case Kind.Char: to.Write((ushort)(char)v!); break;
            case Kind.Nullable:
                to.Write(v != null);
                if (v != null) { var t = Nullable.GetUnderlyingType(type)!; Put(w, KindOf(t), t, v); }
                break;
            case Kind.Struct: foreach (var f in PlanOf(type).Fields) Put(w, f.Kind, f.Type, f.Info!.GetValue(v)); break;
            default: Refer(w, v); break;
        }
    }

    // An object: its number, with what makes it the first time; what is in it comes later.
    private void Refer(Writer w, object? o)
    {
        var to = w.To;
        if (o == null) { to.Write7BitEncodedInt(0); return; }
        if (w.Ids.TryGetValue(o, out int id)) { to.Write7BitEncodedInt(id); return; }
        w.Ids[o] = id = w.Ids.Count + 1;
        to.Write7BitEncodedInt(id);
        var type = o.GetType();
        if (_known.TryGetValue(o, out var known))
        {
            to.Write((byte)Made.Known); to.Write(known.Path); to.Write(known.Fixed);
            if (!known.Fixed) { Refer(w, type); if (o is Array k) to.Write7BitEncodedInt(k.Length); w.Line.Enqueue(o); }
            return;
        }
        switch (o)
        {
            case string s: to.Write((byte)Made.Text); to.Write(s); return;
            case Type t: to.Write((byte)Made.OfType); to.Write(NameOf(t)); return;
            case INamedThing n: to.Write((byte)Made.Named); Refer(w, type); to.Write(n.KeptName); return;
            case Array a: to.Write((byte)Made.Array); Refer(w, type); to.Write7BitEncodedInt(a.Length); w.Line.Enqueue(o); return;
            case Delegate d:
                var all = d.GetInvocationList();
                to.Write((byte)Made.Delegate); Refer(w, type); to.Write7BitEncodedInt(all.Length);
                foreach (var one in all) { to.Write(NameOf(one.Method.DeclaringType!)); to.Write(one.Method.Name); Refer(w, one.Target); }
                return;
        }
        if (type.IsValueType) { to.Write((byte)Made.Boxed); Refer(w, type); Say(w, new Field { Name = "", Kind = KindOf(type), Type = type }); Put(w, KindOf(type), type, o); return; }
        if (type.Namespace == null || type.Namespace != _space && !type.Namespace.StartsWith(_space + ".") && Gathers(type) == Made.Object && type != typeof(object))
            throw new NotSupportedException($"A state cannot hold a {type.FullName}.");
        to.Write((byte)Gathers(type));
        Refer(w, type);
        w.Line.Enqueue(o);
    }

    private void Contents(Writer w, object o)
    {
        var type = o.GetType();
        if (o is Array a)
        {
            var e = type.GetElementType()!;
            if (Plain(e)) { w.To.Write(Raw(a)); return; }
            var kind = KindOf(e);
            foreach (var v in a) Put(w, kind, e, v);
            return;
        }
        switch (Gathers(type))
        {
            case Made.Map:
                var map = (IDictionary)o;
                w.To.Write7BitEncodedInt(map.Count);
                var (k, val) = (type.GetGenericArguments()[0], type.GetGenericArguments()[1]);
                foreach (DictionaryEntry e in map) { Put(w, KindOf(k), k, e.Key); Put(w, KindOf(val), val, e.Value); }
                return;
            case Made.List or Made.Queue or Made.Set:
                var one = type.GetGenericArguments()[0];
                var them = ((IEnumerable)o).Cast<object?>().ToList();
                w.To.Write7BitEncodedInt(them.Count);
                foreach (var v in them) Put(w, KindOf(one), one, v);
                return;
        }
        foreach (var f in PlanOf(type).Fields) Put(w, f.Kind, f.Type, f.Info!.GetValue(o));
    }

    // ---- giving back

    private sealed class Reader(byte[] bytes)
    {
        public readonly BinaryReader From = new(new MemoryStream(bytes), Encoding.UTF8);
        public readonly List<object?> Things = [null];
        public readonly List<(Type Type, Plan? Plan)> Types = [(typeof(object), null)];
        public readonly Dictionary<Type, (Plan? Plan, Said[] Said)> Ways = new();
        public readonly Queue<(object Thing, Type Type, int Length)> Line = new();
    }

    // What the bytes say a field is: its kind, the type of a struct, of a nullable's value.
    private sealed record Said(Kind Kind, int Type, Said? Inside);

    /// <summary>The game is again what it was. An error leaves it half done: another state must be given.</summary>
    public void Give(byte[] bytes)
    {
        var r = new Reader(bytes);
        if (r.From.ReadInt32() != Mark) throw new InvalidDataException("Not a state.");
        int roots = r.From.ReadInt32();
        for (int i = 0; i < roots; i++) Thing(r);
        int statics = r.From.ReadInt32();
        var set = new List<(FieldInfo, object?)>();
        for (int i = 0; i < statics; i++)
        {
            string name = r.From.ReadString();
            var said = Hear(r);
            var f = Array.Find(_statics, f => f.DeclaringType!.FullName + "." + f.Name == name);
            object? v = Get(r, said, f?.FieldType);
            if (f != null) set.Add((f, v));
        }
        while (r.Line.Count > 0) { var (thing, type, length) = r.Line.Dequeue(); Fill(r, thing, type, length); }
        foreach (var (f, v) in set) f.SetValue(null, v);
    }

    private int TypeId(Reader r)
    {
        int id = r.From.Read7BitEncodedInt();
        if (id < r.Types.Count) return id;
        var type = TypeOf(r.From.ReadString());
        r.Types.Add((type, null));
        if (!r.From.ReadBoolean())
        {
            var parts = new Said[r.From.ReadByte()];
            for (int i = 0; i < parts.Length; i++) parts[i] = Hear(r);
            r.Ways[type] = (null, parts);
            return id;
        }
        int n = r.From.Read7BitEncodedInt();
        var own = PlanOf(type).Fields;
        var fields = new Field[n];
        var said = new Said[n];
        for (int i = 0; i < n; i++)
        {
            string name = r.From.ReadString();
            said[i] = Hear(r);
            var f = Array.Find(own, f => f.Name == name && f.Kind == said[i].Kind);
            fields[i] = f ?? new Field { Name = name, Kind = said[i].Kind, Type = typeof(object) };
        }
        var plan = new Plan { Type = type, Fields = fields };
        r.Ways[type] = (plan, said);
        r.Types[id] = (type, plan);
        return id;
    }

    private Said Hear(Reader r)
    {
        var kind = (Kind)r.From.ReadByte();
        return new Said(kind, kind == Kind.Struct ? TypeId(r) : 0, kind == Kind.Nullable ? Hear(r) : null);
    }

    private object? Get(Reader r, Said said, Type? type)
    {
        var from = r.From;
        object v;
        switch (said.Kind)
        {
            case Kind.Bool: return from.ReadBoolean();
            case Kind.Byte: v = from.ReadByte(); break;
            case Kind.SByte: v = from.ReadSByte(); break;
            case Kind.Short: v = from.ReadInt16(); break;
            case Kind.UShort: v = from.ReadUInt16(); break;
            case Kind.Int: v = from.ReadInt32(); break;
            case Kind.UInt: v = from.ReadUInt32(); break;
            case Kind.Long: v = from.ReadInt64(); break;
            case Kind.ULong: v = from.ReadUInt64(); break;
            case Kind.Float: return from.ReadSingle();
            case Kind.Double: return from.ReadDouble();
            case Kind.Char: return (char)from.ReadUInt16();
            case Kind.Nullable: return from.ReadBoolean() ? Get(r, said.Inside!, type == null ? null : Nullable.GetUnderlyingType(type)) : null;
            case Kind.Struct:
                var made = r.Types[said.Type].Type;
                object box = RuntimeHelpers.GetUninitializedObject(made);
                FillFields(r, box);
                return box;
            default: return Thing(r);
        }
        return type is { IsEnum: true } ? Enum.ToObject(type, v) : v;
    }

    private void FillFields(Reader r, object to)
    {
        var (plan, said) = r.Ways[to.GetType()];
        for (int i = 0; i < said.Length; i++)
        {
            var f = plan!.Fields[i];
            object? v = Get(r, said[i], f.Info == null ? null : f.Type);
            f.Info?.SetValue(to, v);
        }
    }

    private object? Thing(Reader r)
    {
        var from = r.From;
        int id = from.Read7BitEncodedInt();
        if (id < r.Things.Count) return r.Things[id];
        int at = r.Things.Count;
        r.Things.Add(null);
        object Keep(object o) { r.Things[at] = o; return o; }
        var made = (Made)from.ReadByte();
        switch (made)
        {
            case Made.Known:
            {
                string path = from.ReadString();
                bool same = from.ReadBoolean();
                _byPath.TryGetValue(path, out var known);
                if (same) return Keep(known ?? throw new InvalidDataException($"No {path} any more."));
                var type = r.Types[TypeId(r)].Type;
                int length = type.IsArray ? from.Read7BitEncodedInt() : 0;
                if (known == null || known.GetType() != type || known is Array a && a.Length != length) known = New(type, length);
                r.Line.Enqueue((Keep(known), type, length));
                return known;
            }
            case Made.Text: return Keep(from.ReadString());
            case Made.OfType: return Keep(TypeOf(from.ReadString()));
            case Made.Named: { var type = r.Types[TypeId(r)].Type; return Keep(_named(type, from.ReadString())); }
            case Made.Delegate:
            {
                var type = r.Types[TypeId(r)].Type;
                Delegate? all = null;
                for (int n = from.Read7BitEncodedInt(); n > 0; n--)
                {
                    var owner = TypeOf(from.ReadString());
                    string name = from.ReadString();
                    object? target = Thing(r);
                    var takes = type.GetMethod("Invoke")!.GetParameters().Select(p => p.ParameterType).ToArray();
                    var method = owner.GetMethod(name, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null, takes, null) ?? throw new InvalidDataException($"No {owner.Name}.{name} any more.");
                    all = Delegate.Combine(all, target == null ? Delegate.CreateDelegate(type, method) : Delegate.CreateDelegate(type, target, method));
                }
                return Keep(all!);
            }
            case Made.Boxed: { var type = r.Types[TypeId(r)].Type; return Keep(Get(r, Hear(r), type)!); }
            default:
            {
                var type = r.Types[TypeId(r)].Type;
                int length = made == Made.Array ? from.Read7BitEncodedInt() : 0;
                var o = Keep(New(type, length));
                r.Line.Enqueue((o, type, length));
                return o;
            }
        }
    }

    private static object New(Type type, int length) => type.IsArray ? Array.CreateInstance(type.GetElementType()!, length)
        : Gathers(type) != Made.Object ? Activator.CreateInstance(type)! : RuntimeHelpers.GetUninitializedObject(type);

    private void Fill(Reader r, object o, Type type, int length)
    {
        if (o is Array a)
        {
            var e = type.GetElementType()!;
            if (Plain(e)) { r.From.BaseStream.ReadExactly(Raw(a)); return; }
            var said = r.Ways[type].Said[0];
            for (int i = 0; i < length; i++) a.SetValue(Get(r, said, e), i);
            return;
        }
        switch (Gathers(type))
        {
            case Made.Map:
                var map = (IDictionary)o;
                map.Clear();
                var (k, v) = (type.GetGenericArguments()[0], type.GetGenericArguments()[1]);
                var (sk, sv) = (r.Ways[type].Said[0], r.Ways[type].Said[1]);
                for (int n = r.From.Read7BitEncodedInt(); n > 0; n--) { object key = Get(r, sk, k)!; map[key] = Get(r, sv, v); }
                return;
            case Made.List or Made.Queue or Made.Set:
                var one = type.GetGenericArguments()[0];
                var s = r.Ways[type].Said[0];
                type.GetMethod("Clear")!.Invoke(o, null);
                var add = type.GetMethod(Gathers(type) == Made.Queue ? "Enqueue" : "Add")!;
                for (int n = r.From.Read7BitEncodedInt(); n > 0; n--) add.Invoke(o, [Get(r, s, one)]);
                return;
        }
        FillFields(r, o);
    }
}
