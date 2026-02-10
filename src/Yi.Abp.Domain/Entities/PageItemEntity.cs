using PropertyChanged;
using SqlSugar;
using Volo.Abp.Domain.Entities;

namespace Yi.Abp.Domain.Entities;

[AddINotifyPropertyChangedInterface]
[SugarTable("PageItem")]
public class PageItemEntity : Entity<Guid>
{
	[SugarColumn(ColumnName = "Id", IsPrimaryKey = true)]
	public override Guid Id { get; protected set; }
}
