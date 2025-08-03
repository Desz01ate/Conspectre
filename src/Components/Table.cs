namespace Conspectre.Components;

using Spectre.Console;
using Spectre.Console.Rendering;

public class TableColumn
{
    public string Header { get; set; } = string.Empty;

    public string PropertyName { get; set; } = string.Empty;

    public Func<object, string>? ValueFormatter { get; set; }

    public int? Width { get; set; }

    public Justify Alignment { get; set; } = Justify.Left;

    public bool IsSelectable { get; set; } = true;

    public TableColumn(string header, string propertyName)
    {
        this.Header = header;
        this.PropertyName = propertyName;
    }

    public TableColumn WithFormatter(Func<object, string> formatter)
    {
        this.ValueFormatter = formatter;
        return this;
    }

    public TableColumn WithWidth(int width)
    {
        this.Width = width;
        return this;
    }

    public TableColumn WithAlignment(Justify alignment)
    {
        this.Alignment = alignment;
        return this;
    }

    public TableColumn AsNonSelectable()
    {
        this.IsSelectable = false;
        return this;
    }
}

public class Table<T> : BaseFormControl where T : class
{
    private readonly List<TableColumn> _columns = new();
    private readonly List<T> _data = new();
    private int _selectedIndex = 0;
    private int _currentPage = 0;
    private int _itemsPerPage = 10;
    private bool _showPagination = true;
    private bool _showHeaders = true;
    private bool _expandTable = true;
    private Color _selectedRowColor = Color.Yellow;
    private Color _headerColor = Color.White;
    private Color _normalRowColor = Color.Grey;

    public Table(string name, string label) : base(name, label)
    {
    }

    public IReadOnlyList<T> Data => this._data.AsReadOnly();

    public int SelectedIndex => this._selectedIndex;

    public T? SelectedItem => this._data.Count > 0 && this._selectedIndex >= 0 && this._selectedIndex < this._data.Count ? this._data[this._selectedIndex] : null;

    public int TotalPages => this._itemsPerPage > 0 ? (int)Math.Ceiling((double)this._data.Count / this._itemsPerPage) : 1;

    public int CurrentPage => this._currentPage;

    public Table<T> AddColumn(string header, string propertyName, Action<TableColumn>? configure = null)
    {
        var column = new TableColumn(header, propertyName);
        configure?.Invoke(column);
        this._columns.Add(column);
        return this;
    }

    public Table<T> AddColumn(TableColumn column)
    {
        this._columns.Add(column);
        return this;
    }

    public Table<T> WithData(IEnumerable<T> data)
    {
        this._data.Clear();
        this._data.AddRange(data);
        this._selectedIndex = Math.Min(this._selectedIndex, Math.Max(0, this._data.Count - 1));
        return this;
    }

    public Table<T> AddData(T item)
    {
        this._data.Add(item);
        return this;
    }

    public Table<T> AddData(IEnumerable<T> items)
    {
        this._data.AddRange(items);
        return this;
    }

    public Table<T> ClearData()
    {
        this._data.Clear();
        this._selectedIndex = 0;
        this._currentPage = 0;
        return this;
    }

    public Table<T> WithPageSize(int itemsPerPage)
    {
        this._itemsPerPage = Math.Max(1, itemsPerPage);
        this._currentPage = Math.Min(this._currentPage, this.TotalPages - 1);
        return this;
    }

    public Table<T> WithPagination(bool showPagination)
    {
        this._showPagination = showPagination;
        return this;
    }

    public Table<T> WithHeaders(bool showHeaders)
    {
        this._showHeaders = showHeaders;
        return this;
    }

    public Table<T> WithExpanded(bool expanded)
    {
        this._expandTable = expanded;
        return this;
    }

    public Table<T> WithSelectedRowColor(Color color)
    {
        this._selectedRowColor = color;
        return this;
    }

    public Table<T> WithHeaderColor(Color color)
    {
        this._headerColor = color;
        return this;
    }

    public Table<T> WithNormalRowColor(Color color)
    {
        this._normalRowColor = color;
        return this;
    }

    public Table<T> WithStyle(FormControlStyle style)
    {
        this.Style = style;
        return this;
    }

    public Table<T> WithWidth(FormControlWidth widthMode)
    {
        this.WidthMode = widthMode;
        return this;
    }

    public Table<T> WithFixedWidth(int width)
    {
        this.WidthMode = FormControlWidth.Fixed;
        this.FixedWidth = width;
        return this;
    }

    public void SelectItem(int index)
    {
        if (index >= 0 && index < this._data.Count)
        {
            this._selectedIndex = index;

            // Adjust page if needed
            var pageForIndex = index / this._itemsPerPage;

            if (pageForIndex != this._currentPage)
            {
                this._currentPage = pageForIndex;
            }

            this.OnSelectionChanged();
        }
    }

    public void NextPage()
    {
        if (this._currentPage < this.TotalPages - 1)
        {
            this._currentPage++;

            // Move selection to the first item of the new page
            this._selectedIndex = this._currentPage * this._itemsPerPage;

            this.OnSelectionChanged();
        }
    }

    public void PreviousPage()
    {
        if (this._currentPage > 0)
        {
            this._currentPage--;

            // Move selection to the first item of the new page
            this._selectedIndex = this._currentPage * this._itemsPerPage;

            this.OnSelectionChanged();
        }
    }

    private List<T> GetPageData()
    {
        if (!this._showPagination || this._itemsPerPage <= 0)
            return this._data;

        var skip = this._currentPage * this._itemsPerPage;
        return this._data.Skip(skip).Take(this._itemsPerPage).ToList();
    }

    public override ValueTask<IRenderable> RenderAsync()
    {
        if (this._columns.Count == 0)
        {
            return ValueTask.FromResult<IRenderable>(new Text("No columns defined"));
        }

        var table = new Spectre.Console.Table();

        if (this._expandTable)
        {
            table.Expand();
        }

        // Add columns
        if (this._showHeaders)
        {
            foreach (var column in this._columns)
            {
                var header = $"[bold {this._headerColor}]{column.Header.EscapeMarkup()}[/]";
                var tableColumn = table.AddColumn(header);

                if (column.Width.HasValue)
                {
                    tableColumn.Width(column.Width.Value);
                }

                tableColumn.Alignment(column.Alignment);
            }
        }
        else
        {
            foreach (var column in this._columns)
            {
                var tableColumn = table.AddColumn("");

                if (column.Width.HasValue)
                {
                    tableColumn.Width(column.Width.Value);
                }

                tableColumn.Alignment(column.Alignment);
            }
        }

        // Add rows
        var pageData = this.GetPageData();
        var startIndex = this._currentPage * this._itemsPerPage;

        for (int i = 0; i < pageData.Count; i++)
        {
            var item = pageData[i];
            var globalIndex = startIndex + i;
            var isSelected = globalIndex == this._selectedIndex && this.IsFocused;

            var rowValues = new List<string>();

            foreach (var column in this._columns)
            {
                var value = this.GetCellValue(item, column);
                var formattedValue = column.ValueFormatter?.Invoke(item) ?? value?.ToString() ?? "";

                if (isSelected && column.IsSelectable)
                {
                    formattedValue = $"[{this._selectedRowColor}]{formattedValue.EscapeMarkup()}[/]";
                }
                else
                {
                    formattedValue = $"[{this._normalRowColor}]{formattedValue.EscapeMarkup()}[/]";
                }

                rowValues.Add(formattedValue);
            }

            table.AddRow(rowValues.ToArray());
        }

        IRenderable content = table;

        // Add pagination info if enabled
        if (this._showPagination && this.TotalPages > 1)
        {
            var paginationText = $"[dim]Page {this._currentPage + 1} of {this.TotalPages} | {this._data.Count} total items[/]";
            content = new Rows(content, new Text(""), new Markup(paginationText));
        }

        return ValueTask.FromResult(content);
    }

    private object? GetCellValue(T item, TableColumn column)
    {
        if (string.IsNullOrEmpty(column.PropertyName))
            return null;

        var type = typeof(T);
        var property = type.GetProperty(column.PropertyName);

        if (property == null)
        {
            // Try to get field if property doesn't exist
            var field = type.GetField(column.PropertyName);
            return field?.GetValue(item);
        }

        return property.GetValue(item);
    }

    protected override Task<bool> HandleInputAsyncCore(ConsoleKeyInfo keyInfo, CancellationToken cancellationToken)
    {
        if (this._data.Count == 0)
            return Task.FromResult(false);

        switch (keyInfo.Key)
        {
            case ConsoleKey.UpArrow:
                this.MoveSelectionUp();
                return Task.FromResult(true);

            case ConsoleKey.DownArrow:
                this.MoveSelectionDown();
                return Task.FromResult(true);

            case ConsoleKey.LeftArrow:
                this.PreviousPage();
                return Task.FromResult(true);

            case ConsoleKey.RightArrow:
                this.NextPage();
                return Task.FromResult(true);

            case ConsoleKey.Home:
                this._selectedIndex = 0;
                this._currentPage = 0;
                this.OnSelectionChanged();
                return Task.FromResult(true);

            case ConsoleKey.End:
                this._selectedIndex = this._data.Count - 1;
                this._currentPage = this.TotalPages - 1;
                this.OnSelectionChanged();
                return Task.FromResult(true);

            case ConsoleKey.Enter:
                this.OnItemSelected();
                return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    private void MoveSelectionUp()
    {
        if (this._selectedIndex > 0)
        {
            this._selectedIndex--;

            // Check if we need to go to previous page
            var currentPageStart = this._currentPage * this._itemsPerPage;

            if (this._selectedIndex < currentPageStart)
            {
                this._currentPage--;
            }

            this.OnSelectionChanged();
        }
        else if (this._showPagination && this._currentPage > 0)
        {
            // At the top of current page, move to bottom of previous page
            this._currentPage--;
            var pageData = this.GetPageData();
            this._selectedIndex = (this._currentPage * this._itemsPerPage) + pageData.Count - 1;
            this.OnSelectionChanged();
        }
    }

    private void MoveSelectionDown()
    {
        if (this._selectedIndex < this._data.Count - 1)
        {
            this._selectedIndex++;

            // Check if we need to go to next page
            var currentPageEnd = ((this._currentPage + 1) * this._itemsPerPage) - 1;

            if (this._selectedIndex > currentPageEnd)
            {
                this._currentPage++;
            }

            this.OnSelectionChanged();
        }
        else if (this._showPagination && this._currentPage < this.TotalPages - 1)
        {
            // At the bottom of current page, move to top of next page
            this._currentPage++;
            this._selectedIndex = this._currentPage * this._itemsPerPage;
            this.OnSelectionChanged();
        }
    }

    protected virtual void OnSelectionChanged()
    {
        this.SelectionChanged?.Invoke(this, new TableSelectionChangedEventArgs<T>(this.SelectedIndex, this.SelectedItem));

        // Update Value to the selected item
        base.Value = this.SelectedItem;
    }

    protected virtual void OnItemSelected()
    {
        this.ItemSelected?.Invoke(this, new TableItemSelectedEventArgs<T>(this.SelectedIndex, this.SelectedItem));
    }

    public event EventHandler<TableSelectionChangedEventArgs<T>>? SelectionChanged;

    public event EventHandler<TableItemSelectedEventArgs<T>>? ItemSelected;
}

public class TableSelectionChangedEventArgs<T> : EventArgs where T : class
{
    public int SelectedIndex { get; }

    public T? SelectedItem { get; }

    public TableSelectionChangedEventArgs(int selectedIndex, T? selectedItem)
    {
        this.SelectedIndex = selectedIndex;
        this.SelectedItem = selectedItem;
    }
}

public class TableItemSelectedEventArgs<T> : EventArgs where T : class
{
    public int SelectedIndex { get; }

    public T? SelectedItem { get; }

    public TableItemSelectedEventArgs(int selectedIndex, T? selectedItem)
    {
        this.SelectedIndex = selectedIndex;
        this.SelectedItem = selectedItem;
    }
}