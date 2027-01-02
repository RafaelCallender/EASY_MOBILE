using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BACKGROUND.BACKGROUND_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_ANIMATION;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGE.IMAGE_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.LABELS.LABEL_DEFAULTS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_ANIMATION;
using EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.JOURNAL_VIEW.JOURNAL_MAIN_VIEW;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BORDER.BORDER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS.ENTRY_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQL.SQL_SERVICES.SQL_JOURNAL_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;

namespace EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.JOURNAL_VIEW.JOURNAL_SELECTION_VIEW
{
    public partial class Journal_Selection_View01 : ContentPage
    {
        private Background_Default01 Background_D01 = new Background_Default01();
        private static string[] data01 = new string[100];
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static Button01_Default Button01_D01 = new Button01_Default();
        private static Border01_Default border01_D01 = new Border01_Default();
        private static Image01_Default Image01_D01 = new Image01_Default();
        private static Labels01_Default Labels01_D01 = new Labels01_Default();
        private static Button_Animation01 Button_A01 = new Button_Animation01();
        private static File_Servicesr01 File_S01 = new File_Servicesr01();
        private static Picker01_Animation Picker01_A01 = new Picker01_Animation();
        private static Entrys01_Default Entrys01_D01 = new Entrys01_Default();
        private static Sql_Journal_Services01 Sql_Journal_S01 = new Sql_Journal_Services01();
        private static bool stored_procedure_bool = Sql_Journal_S01.view_journal_database_storedprocedures(out data01[50]);
        private static string stored_procedure_string = data01[50];
        private static string[] stored_procedure_array = stored_procedure_string.Split("\n");
        private static Dictionary<string, Action> _commands = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);
        private static File_Manger02 File_M02 = new File_Manger02();
        public Journal_Selection_View01()
        {
            InitializeComponent();
            load_Selection_View01();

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
            label01.IsVisible = false;
            label02.IsVisible = false;
            border01.IsVisible = false;
            border02.IsVisible = true;
            border03.IsVisible = true;
            button01.IsVisible = true;
            button02.IsVisible = true;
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
            Image01_D01.image01(image01);
            Background_D01.background01(this);
            image01.Source = File_M02.source[(int)File_Manger02.image_index01.Easy_Callender_page_1];
            Entrys01_D01.Entrys02(entry01);
            border01_D01.border008(border01);
            border01_D01.border002(border02);
            border01_D01.border008(border03);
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

        private void Picker01_SelectedIndexChanged(object? sender, EventArgs e)
        {

            switch (stored_procedure_array[picker01.SelectedIndex])
            {
                case "find_message_using_message":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_message_using_upload":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_message_using_username":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_upload_using_message":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_upload_using_upload":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_upload_using_username":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_username_using_message":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_username_using_upload":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "find_username_using_username":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
                case "insert_journal":
                    load_default_view02();
                    label01.Text = string.Empty;
                    label02.Text = string.Empty;
                    break;
            }
        }
        private void load_Selection_data01()
        {
            string procedure = stored_procedure_array[picker01.SelectedIndex].Trim();
            switch (stored_procedure_array[picker01.SelectedIndex])
            {
                case "insert_journal":
                    _commands.Add(procedure, insert_journal);
                    break;
                case "find_message_using_message":
                    _commands.Add(procedure, find_message_using_message);
                    break;
                case "find_message_using_upload":
                    _commands.Add(procedure, find_message_using_upload);
                    break;
                case "find_message_using_username":
                    _commands.Add(procedure, find_message_using_username);
                    break;
                case "find_upload_using_message":
                    _commands.Add(procedure, find_upload_using_message);
                    break;
                case "find_upload_using_upload":
                    _commands.Add(procedure, find_upload_using_upload);
                    break;
                case "find_upload_using_username":
                    _commands.Add(procedure, find_upload_using_username);
                    break;
                case "find_username_using_message":
                    _commands.Add(procedure, find_username_using_message);
                    break;
                case "find_username_using_upload":
                    _commands.Add(procedure, find_username_using_upload);
                    break;
                case "find_username_using_username":
                    _commands.Add(procedure, find_username_using_username);
                    break;

            }
        }


        private void insert_journal()
        {
            label01.Text = $"not yet developed \n";
        }

        private void find_message_using_message()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_message_using_message(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
            }

        }
        private void find_message_using_upload()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_message_using_upload(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
            }

        }
        private void find_message_using_username()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_message_using_username(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
            }

        }
        private void find_upload_using_message()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_upload_using_message(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
            }
        }
        private void find_upload_using_upload()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_upload_using_upload(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
            }

        }
        private void find_upload_using_username()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_upload_using_username(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
            }

        }
        private void find_username_using_message()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_username_using_message(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
            }

        }
        private void find_username_using_upload()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_username_using_upload(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
            }

        }
        private void find_username_using_username()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                if (Sql_Journal_S01.find_username_using_username(entry01.Text, out data01[24]) == true)
                {
                    label02.Text = data01[24];
                }
                else
                {
                    label02.Text = data01[24];
                }
            }
            else
            {
                label02.Text = data01[23];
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
            await button02.Navigation.PushAsync(new Journal_Main_View01());
        }
    }
}