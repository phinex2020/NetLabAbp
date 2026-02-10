namespace Yi.Abp.Domain.Shared.Enums;

public enum DbEnum
{
	Default = 0,
	Wzszxyy = 1,
	Jhfybjy = 2,
	Zjsrmyy = 3
}

/// <summary>
/// 数据库枚举属性，用于标记实体对应的数据库
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public class DbEnumAttribute : Attribute
{
	public DbEnumAttribute(DbEnum database = DbEnum.Default)
	{
		Database = database;
	}

	public DbEnum Database { get; }
}
