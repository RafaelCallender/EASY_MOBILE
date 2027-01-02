using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BACKGROUND.BACKGROUND_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_ANIMATION;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGE.IMAGE_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.LABELS.LABEL_DEFAULTS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_ANIMATION;
using EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.SCIENCE_VIEW.SCIENCE_MAIN_VIEW;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BORDER.BORDER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS.ENTRY_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQLITE.SQLITE_SERVICES.SQLITE_CHEMISTRY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SCIENCE_SERVICES.CHEMISTRY.CHEMISTRY_SERVICES;
namespace EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.SCIENCE_VIEW.SCIENCE_SELECTION_VIEW
{
    public partial class Science_Selection_View03 : ContentPage
    {
        private Background_Default01 Background_D01 = new Background_Default01();
        private static string[] data01 = new string[100];
        private static Button01_Default Button01_D01 = new Button01_Default();
        private static Image01_Default Image01_D01 = new Image01_Default();
        private static Labels01_Default Labels01_D01 = new Labels01_Default();
        private static Sqlite_Chemistry_Services01 Sqlite_Chemistry_S01 = new Sqlite_Chemistry_Services01();
        private static Chemistry_Services01 Chemistry_Serv01 = new Chemistry_Services01();
        private static bool stored_procedure_bool = Sqlite_Chemistry_S01.view_chemistry_database_storedprocedures(out data01[50]);
        private static string stored_procedure_string = data01[50];
        private static string[] stored_procedure_array = stored_procedure_string.Split("\n");
        private static string menu_string = $"find_element_using_sqlite\n" +
                                           $"view_all_elements_using_sqlite\n" +
                                    $"view_category_elements_using_sqlite\n" +
                                    $"find_category_elements_using_sqlite\n";
        private static string[] menu_array01 = menu_string.Split("\n");

        private static string menu_string01 = "Alkali Metals\n" +
                                                 $"Alkaline Earth Metals\n" +
                                                 $"Transition Metals\n" +
                                                 $"Lanthanides Rare Earth Metals\n" +
                                                 $"Noble Gases\n" +
                                                 $"Actinides\n" +
                                                 $"Nonmetal Gases at Room Temperature\n";
        private static string[] menu_array02 = menu_string01.Split("\n");

        private static Button_Animation01 Button_A01 = new Button_Animation01();
        private static Picker01_Animation Picker01_A01 = new Picker01_Animation();
        private static Entrys01_Default Entrys01_D01 = new Entrys01_Default();
        private static Border01_Default border01_D01 = new Border01_Default();
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static Dictionary<string, Action> _commands = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);
        private static File_Manger02 File_M02 = new File_Manger02();

        public Science_Selection_View03()
        {
            InitializeComponent();
            load_Selection_View01();
        }

        private void load_default_view()
        {

            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;
            border04.IsVisible = false;
            border05.IsVisible = false;

        }
        private void load_default_view01()
        {

            border01.IsVisible = true;
            border02.IsVisible = true;
            border03.IsVisible = true;
            border04.IsVisible = false;
            border05.IsVisible = false;

        }

        private void load_default_view03()
        {

            border01.IsVisible = true;
            border02.IsVisible = true;
            border03.IsVisible = true;
            border04.IsVisible = false;
            border05.IsVisible = true;

        }
        private void load_default_view04()
        {

            border01.IsVisible = true;
            border02.IsVisible = true;
            border03.IsVisible = true;
            border04.IsVisible = false;
            border05.IsVisible = true;

        }

        private void load_default_view05()
        {

            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;
            border04.IsVisible = true;
            border05.IsVisible = false;

        }
        private void load_Selection_data01()
        {
            string procedure = menu_array01[picker01.SelectedIndex].Trim();
            switch (procedure)
            {
                case "find_element_using_sqlite":
                    _commands.Add(procedure, find_element_using_sqlite);
                    break;
                case "view_all_elements_using_sqlite":
                    _commands.Add(procedure, view_all_elements_using_sqlite);
                    break;
                case "find_category_elements_using_sqlite":
                    _commands.Add(procedure, find_category_elements_using_sqlite);
                    break;
                case "view_category_elements_using_sqlite":
                    _commands.Add(procedure, view_category_elements_using_sqlite);
                    break;

            }
        }


        private void load_Selection_View01()
        {
            if (stored_procedure_bool == true)
            {
                load_default_view01();

            }
            else
            {
                load_default_view();
                label01.Text = stored_procedure_string;
            }
            Background_D01.background01(this);
            Image01_D01.image01(image01);
            image01.Source = File_M02.source[(int)File_Manger02.image_index01.Easy_Callender_page_1];
            Entrys01_D01.Entrys02(entry01);
            border01_D01.border008(border01);
            border01_D01.border008(border02);
            border01_D01.border008(border03);
            border01_D01.border008(border04);
            Labels01_D01.label04(label01);
            Labels01_D01.label04(label02);
            Labels01_D01.label04(label03);
            Button01_D01.button03(button01);
            Button01_D01.button03(button02);
            button01.Clicked += button01_clicked;
            button02.Clicked += button02_clicked;
            button01.Text = "ok";
            button02.Text = "back";
            picker01.SelectedIndexChanged += Picker01_SelectedIndexChanged;
            picker01.ItemsSource = stored_procedure_array.ToList();
            picker02.ItemsSource = stored_procedure_array.ToList();
            picker01.Title = "Select";
            picker02.Title = "Element Catagory";

        }

        private void Picker01_SelectedIndexChanged(object? sender, EventArgs e)
        {
            switch (menu_array01[picker01.SelectedIndex])
            {
                case "find_element_using_sqlite":
                    load_default_view04();
                    entry01.Placeholder = "element name";
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "view_all_elements_using_sqlite":
                    load_default_view();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_category_elements_using_sqlite":
                    load_default_view05();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "view_category_elements_using_sqlite":
                    load_default_view05();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                default:
                    load_default_view();
                    break;
            }
        }

        private async void find_element_using_sqlite()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                var res01 = await Sqlite_Chemistry_S01.find_my_element(entry01.Text);


                if (res01.success == true)
                {
                    label01.Text = string.Empty;
                    string[] data_array = res01.output.Split("\n");
                    atomic_number.Text = data_array[0];
                    element_name.Text = data_array[1];
                    element_symboles.Text = data_array[2];
                    atomic_mass.Text = data_array[3];
                    electons.Text = data_array[4];
                    protons.Text = data_array[5];
                    neutrons.Text = data_array[6];
                    element_symboles01.Text = data_array[2];
                    element_name01.Text = data_array[1];
                    atomic_number01.Text = data_array[0];
                }
                else
                {

                    atomic_number.Text = string.Empty;
                    element_name.Text = string.Empty;
                    element_symboles.Text = string.Empty;
                    atomic_mass.Text = string.Empty;
                    electons.Text = string.Empty;
                    protons.Text = string.Empty;
                    neutrons.Text = string.Empty;
                    label01.Text = data01[24];
                }
            }
            else
            {
                label01.Text = data01[23];
            }

        }

        private async void view_all_elements_using_sqlite()
        {
            var res01 = await Sqlite_Chemistry_S01.view_all_elements();
            if (res01.success == true)
            {

                label01.Text = res01.output;
            }
            else
            {
                label01.Text = res01.output;
            }
        }
        private async void view_category_elements_using_sqlite()
        {
            var res01 = await Sqlite_Chemistry_S01.view_catagory_type();

            if (res01.success == true)
            {

                label01.Text = res01.output;
            }
            else
            {
                label01.Text = res01.output;
            }

        }
        private async void find_category_elements_using_sqlite()
        {
            var res = await Security_Serv01.isPicker_selected_mobile(picker02);
            if (res.success == true)
            {
                var res01 = await Sqlite_Chemistry_S01.find_my_catagory(picker02.SelectedItem.ToString());
                if (res01.success == true)
                {

                    label01.Text = res.output;
                }
                else
                {
                      Picker01_A01.Picker_scaleto01(picker02);  
                    label01.Text = res.output;
                }


            }
            else
            {
                label01.Text = res.output;
            }
        }
        private async Task load_Selection01()
        {
            var res = await Security_Serv01.isPicker_selected_mobile(picker01);
            if (res.success == true)
            {
                string key = stored_procedure_array[picker01.SelectedIndex].Trim();
                load_Selection_data01();
                if (_commands.TryGetValue(key, out Action action))
                {
                    action();
                    _commands.Clear();
                }
                else
                {
                    label01.Text = $"{key} command not found";
                }
            }
            else
            {
                
                   Picker01_A01.Picker_scaleto01(picker01);       
                label01.Text = res.output;
            }
        }

        private async void button01_clicked(object? sender, EventArgs e)
        {
            await Button_A01.button_translateto(button01);
            await load_Selection01();
        }
        private async void button02_clicked(object? sender, EventArgs e)
        {
            await Button_A01.button_translateto(button02);
            await button02.Navigation.PushAsync(new Science_Main_View01());
        }
    }
}