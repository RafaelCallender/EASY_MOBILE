using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BACKGROUND.BACKGROUND_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_ANIMATION;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGE.IMAGE_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.LABELS.LABEL_DEFAULTS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_ANIMATION;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BORDER.BORDER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGE.IMAGE_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS.ENTRY_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.MYSQL.MYSQL_SERVICES.MYSQL_LANGUAGE_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.LANGUAGE_VIEW.LANGUAGE_MAIN_VIEW;

namespace EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.LANGUAGE_VIEW.LANGUAGE_SELECTION_VIEW
{
    public partial class Language_Selection_View03 : ContentPage
    {
        private Background_Default01 Background_D01 = new Background_Default01();
        private static string[] data01 = new string[100];
        private static Button01_Default Button01_D01 = new Button01_Default();
        private static Border01_Default border01_D01 = new Border01_Default();
        private static Image01_Default Image01_D01 = new Image01_Default();
        private static Labels01_Default Labels01_D01 = new Labels01_Default();
        private static MySql_Language_Services01 MySql_Language_Services01 = new MySql_Language_Services01();
        private static bool stored_procedure_bool = MySql_Language_Services01.view_languge_database_storedprocedures(out data01[50]);
        private static string stored_procedure_string = data01[50];
        private static string[] stored_procedure_array = stored_procedure_string.Split("\n");
        private static Dictionary<string, Action> _commands = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);
        private static Button_Animation01 Button_A01 = new Button_Animation01();
        private static Picker01_Animation Picker01_A01 = new Picker01_Animation();
        private static Entrys01_Default Entrys01_D01 = new Entrys01_Default();
        private static File_Manger02 File_M02 = new File_Manger02();
        private static Picker01_Default Picker01_D = new Picker01_Default();
        private static Security_Services01 Security_Serv01 = new Security_Services01();


        public Language_Selection_View03()
        {

            InitializeComponent();
            load_Selection_View01();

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
            Picker01_D.picker01(picker01);
            Labels01_D01.label04(label01);
            Labels01_D01.label04(label02);
            Button01_D01.button03(button01);
            Button01_D01.button03(button02);
            button01.Clicked += button01_clicked;
            button02.Clicked += button02_clicked;
            button01.Text = "ok";
            button02.Text = "back";
            picker01.SelectedIndexChanged += Picker01_SelectedIndexChanged;
            picker01.ItemsSource = stored_procedure_array.ToList();
            picker01.Title = "Select";

        }

        private void load_default_view()
        {

            label01.IsVisible = true;
            label02.IsVisible = false;
            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = false;
            button01.IsVisible = false;
            button02.IsVisible = true;
        }
        private void load_default_view01()
        {

            label01.IsVisible = false;
            label02.IsVisible = false;
            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;
            button01.IsVisible = true;
            button02.IsVisible = true;
        }
        private void load_default_view02()
        {

            label01.IsVisible = true;
            border01.IsVisible = true;
            border02.IsVisible = true;
            border03.IsVisible = true;
            button01.IsVisible = true;
            button02.IsVisible = true;
        }
        private void Picker01_SelectedIndexChanged(object? sender, EventArgs e)
        {

            switch (stored_procedure_array[picker01.SelectedIndex])
            {
                case "find_code_using_code":
                    load_default_view02();
                    entry01.Placeholder = "code";
                    label02.Text = string.Empty;
                    break;
                case "find_code_using_language":
                    load_default_view02();
                    entry01.Placeholder = "language";
                    label02.Text = string.Empty;
                    break;
                case "find_language_using_code":
                    load_default_view02();
                    entry01.Placeholder = "code";
                    label02.Text = string.Empty;
                    break;
                case "find_language_using_Language":
                    load_default_view02();
                    entry01.Placeholder = "code";
                    label02.Text = string.Empty;
                    break;
                case "insert_language":
                    load_default_view02();
                    label02.Text = string.Empty;
                    break;
                case "view_all_data_from_language_table":
                    load_default_view01();
                    entry01.Placeholder = string.Empty;
                    label02.Text = string.Empty;
                    break;
            }
        }

        private void load_Selection_data01()
        {
            string procedure = stored_procedure_array[picker01.SelectedIndex].Trim();
            switch (stored_procedure_array[picker01.SelectedIndex])
            {
                case "find_code_using_code":
                    _commands.Add(procedure, find_code_using_code);
                    break;
                case "find_code_using_language":
                    _commands.Add(procedure, find_code_using_language);
                    break;
                case "find_language_using_code":
                    _commands.Add(procedure, find_language_using_code);
                    break;
                case "find_language_using_Language":
                    _commands.Add(procedure, find_language_using_Language);
                    break;
                case "insert_language":
                    _commands.Add(procedure, insert_language);
                    break;
                case "view_all_data_from_language_table":
                    _commands.Add(procedure, view_all_data_from_language_table);
                    break;
                case "view_languge_database_storedprocedures":
                    _commands.Add(procedure, view_languge_database_storedprocedures);
                    break;
            }
        }

        private void find_code_using_code()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (MySql_Language_Services01.find_code_using_code(entry01.Text, out data01[24]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = data01[24];
                }
                else
                {
                    label01.Text = data01[24];
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = data01[23];
            }

        }
        private void find_code_using_language()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (MySql_Language_Services01.find_code_using_language(entry01.Text, out data01[24]) == true)
                {
                    label01.Text = data01[24];
                }
                else
                {
                    label01.Text = data01[24];
                }
            }
            else
            {
                label01.Text = data01[23];
            }
        }
        private void find_language_using_code()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (MySql_Language_Services01.find_language_using_code(entry01.Text, out data01[24]) == true)
                {
                    label01.Text = data01[24];
                }
                else
                {
                    label01.Text = data01[24];
                }
            }
            else
            {
                label01.Text = data01[23];
            }

        }
        private void find_language_using_Language()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (MySql_Language_Services01.find_language_using_Language(entry01.Text, out data01[24]) == true)
                {
                    label01.Text = data01[24];
                }
                else
                {
                    label01.Text = data01[24];
                }
            }
            else
            {
                label01.Text = data01[23];
            }
        }
        private void insert_language()
        {
            label01.Text = "not yet developed";
        }
        private void view_all_data_from_language_table()
        {
            if (MySql_Language_Services01.view_all_data_from_language_table(out data01[24]) == true)
            {
                label01.Text = data01[24];
            }
            else
            {
                label01.Text = data01[24];
            }
        }
        private void view_languge_database_storedprocedures()
        {
            if (MySql_Language_Services01.view_languge_database_storedprocedures(out data01[24]) == true)
            {
                label01.Text = data01[24];
            }
            else
            {
                label01.Text = data01[24];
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
            await button02.Navigation.PushAsync(new Language_Main_View01());
        }
    }
}
