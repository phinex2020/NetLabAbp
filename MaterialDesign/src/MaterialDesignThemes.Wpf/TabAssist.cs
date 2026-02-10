namespace MaterialDesignThemes.Wpf;

public enum TabControlHeaderBehavior
{
    Scrolling,
    Wrapping
}

public static class TabAssist
{
    #region 新增属性

    // 新增：可关闭TabItem属性
    public static readonly DependencyProperty IsClosableProperty = DependencyProperty.RegisterAttached(
        "IsClosable", typeof(bool), typeof(TabAssist), new PropertyMetadata(false));

    // 新增：关闭命令
    public static readonly DependencyProperty CloseTabCommandProperty = DependencyProperty.RegisterAttached(
        "CloseTabCommand", typeof(ICommand), typeof(TabAssist), new PropertyMetadata(null));

    // 新增：关闭命令参数
    public static readonly DependencyProperty CloseTabCommandParameterProperty = DependencyProperty.RegisterAttached(
        "CloseTabCommandParameter", typeof(object), typeof(TabAssist), new PropertyMetadata(null));

    // 新增：TabItem最大宽度
    public static readonly DependencyProperty TabItemMaxWidthProperty = DependencyProperty.RegisterAttached(
        "TabItemMaxWidth", typeof(double), typeof(TabAssist), new PropertyMetadata(double.NaN));

    public static void SetIsClosable(DependencyObject element, bool value)
                    => element.SetValue(IsClosableProperty, value);

    public static bool GetIsClosable(DependencyObject element)
        => (bool)element.GetValue(IsClosableProperty);

    public static void SetCloseTabCommand(DependencyObject element, ICommand value)
        => element.SetValue(CloseTabCommandProperty, value);

    public static ICommand GetCloseTabCommand(DependencyObject element)
        => (ICommand)element.GetValue(CloseTabCommandProperty);

    public static void SetCloseTabCommandParameter(DependencyObject element, object value)
        => element.SetValue(CloseTabCommandParameterProperty, value);

    public static object GetCloseTabCommandParameter(DependencyObject element)
        => element.GetValue(CloseTabCommandParameterProperty);

    public static void SetTabItemMaxWidth(DependencyObject element, double value)
        => element.SetValue(TabItemMaxWidthProperty, value);

    public static double GetTabItemMaxWidth(DependencyObject element)
        => (double)element.GetValue(TabItemMaxWidthProperty);

    #endregion 新增属性

    public static readonly DependencyProperty HasFilledTabProperty = DependencyProperty.RegisterAttached(
        "HasFilledTab", typeof(bool), typeof(TabAssist), new PropertyMetadata(false));

    public static readonly DependencyProperty HasUniformTabWidthProperty = DependencyProperty.RegisterAttached(
        "HasUniformTabWidth", typeof(bool), typeof(TabAssist), new PropertyMetadata(false));

    public static readonly DependencyProperty HeaderPanelMarginProperty = DependencyProperty.RegisterAttached(
        "HeaderPanelMargin", typeof(Thickness), typeof(TabAssist), new PropertyMetadata(default(Thickness)));

    public static readonly DependencyProperty BindableIsItemsHostProperty =
        DependencyProperty.RegisterAttached("BindableIsItemsHost", typeof(Visibility), typeof(TabAssist), new PropertyMetadata(Visibility.Collapsed, OnBindableIsItemsHostChanged));

    public static readonly DependencyProperty TabHeaderCursorProperty =
        DependencyProperty.RegisterAttached("TabHeaderCursor", typeof(Cursor), typeof(TabAssist), new PropertyMetadata(Cursors.Hand));

    public static readonly DependencyProperty HeaderBehaviorProperty =
        DependencyProperty.RegisterAttached("HeaderBehavior", typeof(TabControlHeaderBehavior), typeof(TabAssist),
            new PropertyMetadata(TabControlHeaderBehavior.Scrolling));

    public static void SetHasFilledTab(DependencyObject element, bool value)
                                            => element.SetValue(HasFilledTabProperty, value);

    public static bool GetHasFilledTab(DependencyObject element)
        => (bool)element.GetValue(HasFilledTabProperty);

    public static void SetHasUniformTabWidth(DependencyObject element, bool value)
        => element.SetValue(HasUniformTabWidthProperty, value);

    public static bool GetHasUniformTabWidth(DependencyObject element)
        => (bool)element.GetValue(HasUniformTabWidthProperty);

    public static void SetHeaderPanelMargin(DependencyObject element, Thickness value)
        => element.SetValue(HeaderPanelMarginProperty, value);

    public static Thickness GetHeaderPanelMargin(DependencyObject element)
        => (Thickness)element.GetValue(HeaderPanelMarginProperty);

    public static Visibility GetBindableIsItemsHost(DependencyObject obj)
        => (Visibility)obj.GetValue(BindableIsItemsHostProperty);

    public static void SetBindableIsItemsHost(DependencyObject obj, Visibility value)
        => obj.SetValue(BindableIsItemsHostProperty, value);

    public static Cursor GetTabHeaderCursor(DependencyObject obj)
        => (Cursor)obj.GetValue(TabHeaderCursorProperty);

    public static void SetTabHeaderCursor(DependencyObject obj, Cursor value)
        => obj.SetValue(TabHeaderCursorProperty, value);

    public static TabControlHeaderBehavior GetHeaderBehavior(DependencyObject obj)
        => (TabControlHeaderBehavior)obj.GetValue(HeaderBehaviorProperty);

    public static void SetHeaderBehavior(DependencyObject obj, TabControlHeaderBehavior value)
        => obj.SetValue(HeaderBehaviorProperty, value);

    private static void OnBindableIsItemsHostChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Panel panel)
        {
            panel.IsItemsHost = (Visibility)e.NewValue == Visibility.Visible;
        }
    }
}
