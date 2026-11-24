using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NexusPipeline.Utils;
using System.Collections;
using System.Collections.ObjectModel;
using System.Reflection;

namespace NexusLauncher.Utils
{
	[Flags]
	public enum MemberKind
	{
		Invalid = 0,
		Field = 1 << 1,
		Property = 1 << 2,
	}

	public partial class ObjectMemberValue : ObservableObject
	{
		[ObservableProperty] private string _value = string.Empty;

		public ObjectMemberValue(object? value)
		{
			SetValue(value);
		}

		public void SetValue(object? value)
		{
			Value = Reflection.Format(value);
		}

		public object? GetValue(Type type)
		{
			return Reflection.Parse(Value, type);
		}
	}

	public abstract class ObjectMember : ObservableObject
	{
		public object Target { get; }
		public MemberInfo Info { get; }
		public MemberKind Kind { get; }
		public Type Type { get; }

		public ObjectMember(object target, MemberInfo info, MemberKind kind, Type type)
		{
			Target = target;
			Info = info;
			Kind = kind;
			Type = type;
		}

		public abstract void Apply();

		protected void SetValue(object? value)
		{
			switch (Kind)
			{
				case MemberKind.Field: (Info as FieldInfo)!.SetValue(Target, value); break;
				case MemberKind.Property: (Info as PropertyInfo)!.SetValue(Target, value); break;
			}
		}

		protected object? GetValue()
		{
			switch (Kind)
			{
				case MemberKind.Field: return (Info as FieldInfo)!.GetValue(Target);
				case MemberKind.Property: return (Info as PropertyInfo)!.GetValue(Target);
			}

			return null;
		}
	}

	public sealed class ObjectMemberView
	{
		public object Target { get; }
		public ObservableCollection<ObjectMember> Members { get; } = new();

		public ObjectMemberView(object target, MemberKind kinds, Func<MemberInfo, bool>? ignore = null)
		{
			Target = target ?? throw new ArgumentNullException();

			var members = Target.GetType().GetMembers(BindingFlags.Instance | BindingFlags.Public);
			foreach (var member in members)
			{
				ExtractInfo(member, out var kind, out var type, out var value);
				if (kind == MemberKind.Invalid || (kind & kinds) == 0)
				{
					continue;
				}

				if (ignore != null && ignore.Invoke(member))
				{
					continue;
				}

				if (ObjectMemberScalar.IsSupported(type))
				{
					Members.Add(new ObjectMemberScalar(Target, member, kind, type, type, value));
				}
				else if (ObjectMemberList.IsSupported(type, out var elementType))
				{
					Members.Add(new ObjectMemberList(Target, member, kind, type, elementType, value));
				}
				else if (ObjectMemberDictionary.IsSupported(type, out var keyType, out var valueType))
				{
					Members.Add(new ObjectMemberDictionary(Target, member, kind, type, keyType, valueType, value));
				}
			}
		}

		public void Apply()
		{
			foreach (var member in Members)
			{
				member.Apply();
			}
		}

		private void ExtractInfo(MemberInfo member, out MemberKind kind, out Type type, out object? value)
		{
			if (member is FieldInfo field)
			{
				kind = MemberKind.Field;
				type = field.FieldType;
				value = field.GetValue(Target);
			}
			else if (member is PropertyInfo property && property.GetMethod?.IsPublic == true && property.SetMethod?.IsPublic == true)
			{
				kind = MemberKind.Property;
				type = property.PropertyType;
				value = property.GetValue(Target);
			}
			else
			{
				kind = MemberKind.Invalid;
				type = null!;
				value = null!;
			}
		}
	}

	#region SupportedType

	public partial class ObjectMemberScalar : ObjectMember
	{
		public Type ScalarType { get; }

		[ObservableProperty] private ObjectMemberValue _value;

		public ObjectMemberScalar(object target, MemberInfo info, MemberKind kind, Type type, Type scalarType, object? value) : base(target, info, kind, type)
		{
			ScalarType = scalarType;
			_value = new ObjectMemberValue(value);
		}

		public override void Apply()
		{
			SetValue(Value.GetValue(ScalarType));
		}

		public static bool IsSupported(Type type)
		{
			type = Nullable.GetUnderlyingType(type) ?? type;
			return type.IsEnum
				|| type == typeof(bool)
				|| type == typeof(char)
				|| type == typeof(string)
				|| type == typeof(byte)
				|| type == typeof(sbyte)
				|| type == typeof(short)
				|| type == typeof(ushort)
				|| type == typeof(int)
				|| type == typeof(uint)
				|| type == typeof(long)
				|| type == typeof(ulong)
				|| type == typeof(float)
				|| type == typeof(double);
		}

	}

	public partial class ObjectMemberList : ObjectMember
	{
		public Type ElementType { get; }
		public ObservableCollection<ObjectMemberValue> Items { get; } = new();

		public ObjectMemberList(object target, MemberInfo info, MemberKind kind, Type type, Type elementType, object? values) : base(target, info, kind, type)
		{
			ElementType = elementType;
			if (values is IList items)
			{
				foreach (var item in items)
				{
					Items.Add(new ObjectMemberValue(item));
				}
			}
		}

		public override void Apply()
		{
			var list = GetValue() as IList ?? (IList)Activator.CreateInstance(Type)!;
			list.Clear();

			foreach (var item in Items)
			{
				list.Add(item.GetValue(ElementType));
			}

			SetValue(list);
		}

		public static bool IsSupported(Type type, out Type element)
		{
			var generic = type.FindParent(t => t.IsGeneric(typeof(IList<>)), true);
			if (generic == null)
			{
				element = null!;
				return false;
			}

			var args = generic.GetGenericArguments();
			element = args[0];

			return ObjectMemberScalar.IsSupported(element);
		}

		[RelayCommand]
		private void AddItem()
		{
			Items.Add(new ObjectMemberValue(null));
		}

		[RelayCommand]
		private void RemoveItem(ObjectMemberValue item)
		{
			Items.Remove(item);
		}
	}

	public partial class ObjectMemberDictionary : ObjectMember
	{
		public Type KeyType { get; }
		public Type ValueType { get; }
		public ObservableCollection<KeyValuePair<ObjectMemberValue, ObjectMemberValue>> Entries { get; } = new();

		public ObjectMemberDictionary(object target, MemberInfo info, MemberKind kind, Type type, Type keyType, Type valueType, object? values) : base(target, info, kind, type)
		{
			KeyType = keyType;
			ValueType = valueType;
			if (values is IDictionary items)
			{
				foreach (DictionaryEntry entry in items)
				{
					Entries.Add(new KeyValuePair<ObjectMemberValue, ObjectMemberValue>(new ObjectMemberValue(entry.Key), new ObjectMemberValue(entry.Value)));
				}
			}
		}

		public override void Apply()
		{
			var dictionary = GetValue() as IDictionary ?? (IDictionary)Activator.CreateInstance(Type)!;
			dictionary.Clear();

			foreach (var (key, value) in Entries)
			{
				dictionary.Add(key.GetValue(KeyType)!, value.GetValue(ValueType));
			}

			SetValue(dictionary);
		}

		public static bool IsSupported(Type type, out Type key, out Type value)
		{
			var generic = type.FindParent(t => t.IsGeneric(typeof(IDictionary<,>)), true);
			if (generic == null)
			{
				key = null!;
				value = null!;
				return false;
			}

			var args = generic.GetGenericArguments();
			key = args[0];
			value = args[1];

			return ObjectMemberScalar.IsSupported(key) && ObjectMemberScalar.IsSupported(value);
		}

		[RelayCommand]
		private void AddEntry()
		{
			Entries.Add(new KeyValuePair<ObjectMemberValue, ObjectMemberValue>(new ObjectMemberValue(null), new ObjectMemberValue(null)));
		}

		[RelayCommand]
		private void RemoveEntry(KeyValuePair<ObjectMemberValue, ObjectMemberValue> entry)
		{
			Entries.Remove(entry);
		}
	}

	#endregion
}
