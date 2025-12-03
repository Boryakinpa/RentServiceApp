using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.EntityFrameworkCore;
using RentServiceApp.DBModels;

namespace RentServiceApp;

public partial class MainWindow : Window
{
    private RentServiceContext _rentServiceContext;
    private Roles _currentRole;
    private Employee _user;
    public ObservableCollection<Equipment> EquipmentList { get; set; } = [];
    public bool IsAdmin => _currentRole == Roles.Admin;
    public bool ShowFilters => _currentRole == Roles.Admin || _currentRole == Roles.Manager;
    public string RoleName { get; set; }
    public string FIO { get; set; }
    public string SearchText { get; set; }
    public bool FilterAvailable { get; set; }

    public MainWindow(Roles role, RentServiceContext serviceContext, Employee user)
    {
        _currentRole = role;
        _rentServiceContext = serviceContext;
        _user = user;
        InitializeComponent();
        initEquipmentList();
        ComboBoxSort.ItemsSource = Enum.GetValues(typeof(SortOption))
            .Cast<SortOption>()
            .Select(o => o.ToDisplayName());
        RoleName = _user.Role.Name;
        FIO = _user.FullName;
        DataContext = this;
    }

    private void initEquipmentList(Expression<Func<Equipment, bool>>? predicate = null)
    {
        IQueryable<Equipment> query = _rentServiceContext.Equipments
            .Include(e => e.Vendor)
            .Include(e => e.Manufacturer)
            .Include(e => e.EquipmentType)
            .Include(e => e.RentUnit)
            .Include(e => e.Orders)
            .AsQueryable();

        if (predicate != null)
            query = query.Where(predicate);

        EquipmentList.Clear();
        foreach (var eq in query.ToList())
        {
            EquipmentList.Add(eq);
        }

        foreach (var equipment in EquipmentList)
        {
            if (string.IsNullOrEmpty(equipment.PhotoPath))
                equipment.PhotoPath = "Images/no-image.png";
        }
    }


    private void ButtonExit_Click(object sender, RoutedEventArgs e)
    {
        new AuthWindow().Show();
        this.Close();
    }

    private void ApplyFilter(object? sender = null, RoutedEventArgs? e = null)
    {
        Expression<Func<Equipment, bool>>? predicate = null;

        if (!string.IsNullOrEmpty(SearchText) || FilterAvailable)
        {
            predicate = e =>
                (string.IsNullOrEmpty(SearchText) ||
                    e.Name.Contains(SearchText) ||
                    e.Description.Contains(SearchText) ||
                    e.EquipmentType.Type.Contains(SearchText) ||
                    e.Vendor.Name.Contains(SearchText) ||
                    e.Manufacturer.Name.Contains(SearchText))
                && (!FilterAvailable || e.Amount > 0);
        }

        initEquipmentList(predicate);

        if (ComboBoxSort.SelectedIndex == 0)
        {
            var temp = new ObservableCollection<Equipment>(EquipmentList);
            EquipmentList.Clear();
            foreach(var equip in temp.OrderBy(e => e.Amount).ToList())
            {
                EquipmentList.Add(equip);
            }
        }
        else if (ComboBoxSort.SelectedIndex == 1)
        {
            var temp = new ObservableCollection<Equipment>(EquipmentList);
            EquipmentList.Clear();
            foreach (var equip in temp.OrderByDescending(e => e.Amount).ToList())
            {
                EquipmentList.Add(equip);
            }
        }
    }

    private void ListBoxEquipments_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (ListBoxEquipments.SelectedItem is Equipment equipment)
        {
            new EquipmentEditorWindow(_rentServiceContext, equipment).ShowDialog();
        }
    }

    private void ButtonCreate_Click(object sender, RoutedEventArgs e)
    {
        new EquipmentEditorWindow(_rentServiceContext, null).ShowDialog();
    }
}

public enum Roles
{
    Admin = 1,
    Manager = 2,
    User = 3,
    Guest = 4
}

public enum SortOption
{
    [Description("По наличию ↑")]
    ByAmountDesc,
    [Description("По наличию ↓")]
    ByAmountAsc
}