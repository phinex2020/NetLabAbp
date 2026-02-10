using System.Windows;
using System.Windows.Controls;
using Yi.Abp.Domain.Shared.Dtos;

namespace NetLab.Wpf.Core.Behaviors;

public static class TreeViewSelectedItemBehavior
{
	// 定义一个附加的依赖项属性 SelectedItem
	public static readonly DependencyProperty SelectedItemProperty =
			DependencyProperty.RegisterAttached(
					"SelectedItem",
					typeof(PageItemModel), // 与你的 TreeNode 类型匹配
					typeof(TreeViewSelectedItemBehavior),
					new FrameworkPropertyMetadata(null, OnSelectedItemChanged)); // 指定属性更改回调

	// Getter
	public static PageItemModel GetSelectedItem(DependencyObject obj)
	{
		return (PageItemModel)obj.GetValue(SelectedItemProperty);
	}

	// Setter
	public static void SetSelectedItem(DependencyObject obj, PageItemModel value)
	{
		obj.SetValue(SelectedItemProperty, value);
	}

	// 当 SelectedItem 附加属性在 XAML 中被设置时触发
	private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (!(d is TreeView treeView))
			return;

		if (e.OldValue is PageItemModel oldItem)
		{
			// 移除旧的事件处理程序
			treeView.SelectedItemChanged -= TreeView_SelectedItemChanged;
		}

		if (e.NewValue is PageItemModel newItem)
		{
			// 添加新的事件处理程序
			treeView.SelectedItemChanged += TreeView_SelectedItemChanged;
			// 尝试同步 UI 选中项到绑定源 (可选，但有时有用)
			if (treeView.SelectedItem != newItem)
			{
				SelectItem(treeView, newItem);
			}
		}
	}

	// 当 TreeView 的内部 SelectedItem 发生变化时触发
	private static void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (sender is TreeView treeView)
		{
			var item = treeView.SelectedItem as PageItemModel;
			// 设置附加属性的值，这会触发绑定更新到 ViewModel
			SetSelectedItem(treeView, item);
		}
	}

	// 辅助方法：在 TreeView 中查找并选中指定的 MenuItemNode
	private static void SelectItem(TreeView treeView, PageItemModel itemToSelect)
	{
		if (treeView == null || itemToSelect == null) return;

		// 使用 ItemContainerGenerator 找到对应的 TreeViewItem
		var container = FindTreeViewItem(treeView.ItemContainerGenerator, itemToSelect);
		if (container != null)
		{
			container.IsSelected = true;
			container.BringIntoView(); // 可选：滚动到选中项
		}
	}

	// 递归查找 TreeViewItem 的辅助方法
	private static TreeViewItem FindTreeViewItem(ItemContainerGenerator generator, PageItemModel itemToSelect)
	{
		if (generator.ContainerFromItem(itemToSelect) is TreeViewItem container)
		{
			return container;
		}

		// 遍历当前层级的所有容器
		foreach (object item in generator.Items)
		{
			container = generator.ContainerFromItem(item) as TreeViewItem;
			if (container != null)
			{
				// 获取其子级的 ItemContainerGenerator
				var subGenerator = container.ItemContainerGenerator;
				// 等待子级生成完毕 (异步操作)
				if (subGenerator.Status != System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
				{
					subGenerator.StatusChanged += (s, args) =>
					{
						if (subGenerator.Status == System.Windows.Controls.Primitives.GeneratorStatus.ContainersGenerated)
						{
							var subContainer = FindTreeViewItem(subGenerator, itemToSelect);
							if (subContainer != null)
							{
								subContainer.IsSelected = true;
								subContainer.BringIntoView();
							}
						}
					};
					continue; // 跳过本次循环，等待异步生成
				}

				// 如果子级已经生成，递归查找
				var subContainer = FindTreeViewItem(subGenerator, itemToSelect);
				if (subContainer != null)
				{
					return subContainer;
				}
			}
		}
		return null;
	}
}
