using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BACKGROUND.BACKGROUND_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_ANIMATION;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BUTTONS.BUTTON_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGE.IMAGE_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.LABELS.LABEL_DEFAULTS;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_ANIMATION;
using EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.USER_VIEW.USER_MAIN_VIEW;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.BORDER.BORDER_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.ENTRYS.ENTRY_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQLITE.SQLITE_SERVICES.SQLITE_UPLOAD_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGEBUTTON.IMAGEBUTTON_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.IMAGEBUTTON.IMAGEBUTTON_DEFAULT;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.MOBILE_TEMPLATE.PICKER.PICKER_DEFAULT;

namespace EASYPROJECT01.EASY_MOBILE.VIEW.PAGES.UPLOAD_VIEW.UPLOAD_SELECTION_VIEW
{
    public partial class Upload_Selection_View03 : ContentPage
    {
        private Background_Default01 Background_D01 = new Background_Default01();
        private static string[] data01 = new string[100];
        private static Picker01_Default Picker01_D = new Picker01_Default();
        private static ImageButton01_Default ImageButton01_D01 = new ImageButton01_Default();
        private static Button01_Default Button01_D01 = new Button01_Default();
        private static Border01_Default border01_D01 = new Border01_Default();
        private static Image01_Default Image01_D01 = new Image01_Default();
        private static Labels01_Default Labels01_D01 = new Labels01_Default();
        private static Sqlite_Upload_Services01 Sqlite_Upload_S01 = new Sqlite_Upload_Services01();
        private static bool stored_proccedure_bool = Sqlite_Upload_S01.view_database_storedprocedures(out data01[50]);
        private static string stored_proccedure_string = data01[50];
        private static string[] stored_proccedure_array = stored_proccedure_string.Split("\n");
        private static Button_Animation01 Button_A01 = new Button_Animation01();
        private static Picker01_Animation Picker01_A01 = new Picker01_Animation();
        private static Entrys01_Default Entrys01_D01 = new Entrys01_Default();
        private static File_Manger02 File_M02 = new File_Manger02();
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static Dictionary<string, Action> _commands = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase);
        private static int counter01 = 0;

        public Upload_Selection_View03()
        {

            InitializeComponent();
            if (stored_proccedure_bool == true)
            {


                load_User_Selection_View03();

            }
            else
            {

                label01.Text = stored_proccedure_string;
            }
        }
        private void load_Selection_data01()
        {

            string procedure = stored_proccedure_array[picker01.SelectedIndex].Trim();
            switch (procedure)
            {

                case "delete_FilePath_using_FilePath":
                    _commands.Add(procedure, delete_FilePath_using_FilePath);
                    break;
                case "delete_OriginalName_using_OriginalName":
                    _commands.Add(procedure, delete_OriginalName_using_OriginalName);
                    break;
                case "delete_StoredName_using_StoredName":
                    _commands.Add(procedure, delete_StoredName_using_StoredName);
                    break;
                case "delete_Username_using_Username":
                    _commands.Add(procedure, delete_Username_using_Username);
                    break;
                case "find_OriginalName_using_FilePath":
                    _commands.Add(procedure, find_OriginalName_using_FilePath);
                    break;
                case "find_OriginalName_using_OriginalName":
                    _commands.Add(procedure, find_OriginalName_using_OriginalName);
                    break;
                case "find_OriginalName_using_StoredName":
                    _commands.Add(procedure, find_OriginalName_using_StoredName);
                    break;
                case "find_OriginalName_using_Username":
                    _commands.Add(procedure, find_OriginalName_using_Username);
                    break;
                case "find_StoredName_using_StoredName":
                    _commands.Add(procedure, find_StoredName_using_StoredName);
                    break;
                case "find_StoredName_using_Username":
                    _commands.Add(procedure, find_StoredName_using_Username);
                    break;
                case "find_username_using_FilePath":
                    _commands.Add(procedure, find_username_using_FilePath);
                    break;
                case "find_username_using_OriginalName":
                    _commands.Add(procedure, find_username_using_OriginalName);
                    break;
                case "find_username_using_StoredName":
                    _commands.Add(procedure, find_username_using_StoredName);
                    break;
                case "find_username_using_username":
                    _commands.Add(procedure, find_username_using_username);
                    break;
                case "insert_data":
                    _commands.Add(procedure, insert_data);
                    break;
                case "update_OriginalName_using_OriginalName":
                    _commands.Add(procedure, update_OriginalName_using_OriginalName);
                    break;
                case "update_StoredName_using_StoredName":
                    _commands.Add(procedure, update_StoredName_using_StoredName);
                    break;
                case "update_username_using_username":
                    _commands.Add(procedure, update_username_using_username);
                    break;
            }
        }
        private void delete_FilePath_using_FilePath()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.delete_FilePath_using_FilePath(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void delete_OriginalName_using_OriginalName()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.delete_OriginalName_using_OriginalName(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void delete_StoredName_using_StoredName()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.delete_StoredName_using_StoredName(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void delete_Username_using_Username()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.delete_Username_using_Username(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_OriginalName_using_FilePath()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_OriginalName_using_FilePath(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_OriginalName_using_OriginalName()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_OriginalName_using_OriginalName(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_OriginalName_using_StoredName()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_OriginalName_using_StoredName(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_OriginalName_using_Username()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_OriginalName_using_Username(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_StoredName_using_StoredName()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_StoredName_using_StoredName(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_StoredName_using_Username()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_StoredName_using_Username(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_username_using_FilePath()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_username_using_FilePath(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_username_using_OriginalName()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_username_using_OriginalName(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_username_using_StoredName()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_username_using_StoredName(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void find_username_using_username()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {

                if (Sqlite_Upload_S01.find_username_using_username(entry01.Text, out data01[25]) == true)
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
                else
                {
                    label01.IsVisible = true;
                    label01.Text = $"{data01[25]}\n";
                }
            }
            else
            {
                label01.IsVisible = true;
                label01.Text = $"{data01[23]}\n";
            }

        }
        private void insert_data()
        {

        }
        private void update_OriginalName_using_OriginalName()
        {
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                label01.Text = string.Empty;
                counter01++;
            }
            else
            {
                label01.Text = data01[23];
                counter01--;
            }
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                counter01++;
                label01.Text = string.Empty;
            }
            else
            {
                label02.Text = data01[23];
                counter01--;

            }
            if (counter01 == 2)
            {
                if (Sqlite_Upload_S01.update_OriginalName_using_OriginalName(entry01.Text, entry02.Text, out data01[25]) == true)
                {
                    label01.Text = data01[25];
                }
                else
                {
                    label02.Text = data01[25];
                }
            }
            else
            {
                label02.Text = "please check errors";
            }

        }
        private void update_StoredName_using_StoredName()
        {


            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                label01.Text = string.Empty;
                counter01++;
            }
            else
            {
                label01.Text = data01[23];
                counter01--;
            }
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                counter01++;
                label01.Text = string.Empty;
            }
            else
            {
                label02.Text = data01[23];
                counter01--;

            }
            if (counter01 == 2)
            {
                if (Sqlite_Upload_S01.update_StoredName_using_StoredName(entry01.Text, entry02.Text, out data01[25]) == true)
                {
                    label01.Text = data01[25];
                }
                else
                {
                    label02.Text = data01[25];
                }
            }
            else
            {
                label02.Text = "please check errors";
            }

        }
        private void update_username_using_username()
        {


            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                label01.Text = string.Empty;
                counter01++;
            }
            else
            {
                label01.Text = data01[23];
                counter01--;
            }
            if (Security_Serv01.empty_string(entry01.Text, out data01[23]) == true)
            {
                counter01++;
                label01.Text = string.Empty;
            }
            else
            {
                label02.Text = data01[23];
                counter01--;

            }
            if (counter01 == 2)
            {
                if (Sqlite_Upload_S01.update_username_using_username(entry01.Text, entry02.Text, out data01[25]) == true)
                {
                    label01.Text = data01[25];
                }
                else
                {
                    label02.Text = data01[25];
                }
            }
            else
            {
                label02.Text = "please check errors";
            }

        }
        private void load_default_view()
        {
            label01.IsVisible = false;
            border01.IsVisible = true;
            border02.IsVisible = false;
            border03.IsVisible = true;

        }
        private void load_User_Selection_View03()
        {
            load_default_view();
            Image01_D01.image01(image01);
            image01.Source = File_M02.source[(int)File_Manger02.image_index01.Easy_Callender_page_1];
            imagebutton01.Source = File_M02.source[(int)File_Manger02.image_index01.Easy_Callender_page_1];
            Entrys01_D01.Entrys01(entry01);
            border01_D01.border001(border01);
            border01_D01.border002(border02);
            border01_D01.border002(border03);
            border01_D01.border002(border04);
            Picker01_D.picker01(picker01);
            Labels01_D01.label01(label01);
            Labels01_D01.label01(label02);
            Labels01_D01.label01(label03);
            Button01_D01.button01(button01);
            Button01_D01.button02(button02);
            Button01_D01.button02(button03);
            ImageButton01_D01.ImageButton01(imagebutton01);
            button01.Clicked += button01_clicked;
            button02.Clicked += button02_clicked;
            button03.Clicked += button03_clicked;
            button01.Text = "ok";
            button02.Text = "back";
            button03.Text = "upload";
            picker01.SelectedIndexChanged += Picker01_SelectedIndexChanged;
            picker01.ItemsSource = stored_proccedure_array.ToList();
            picker01.Title = "Select";
        }

        private void Picker01_SelectedIndexChanged(object? sender, EventArgs e)
        {


            switch (stored_proccedure_array[picker01.SelectedIndex])
            {
                case "delete_client_using_email":
                    load_default_view();
                    break;
                case "delete_FilePath_using_FilePath":
                    load_default_view();
                    break;
                case "delete_OriginalName_using_OriginalName":
                    load_default_view();
                    break;
                case "delete_StoredName_using_StoredName":
                    load_default_view();
                    break;
                case "delete_Username_using_Username":
                    load_default_view();
                    break;
                case "find_OriginalName_using_FilePath":
                    load_default_view();
                    break;
                case "find_OriginalName_using_OriginalName":
                    load_default_view();
                    break;
                case "find_OriginalName_using_StoredName":
                    load_default_view();
                    break;
                case "find_OriginalName_using_Username":
                    load_default_view();
                    break;
                case "find_StoredName_using_StoredName":
                    load_default_view();
                    break;
                case "find_StoredName_using_Username":
                    load_default_view();
                    break;
                case "find_username_using_FilePath":
                    load_default_view();
                    break;
                case "find_username_using_OriginalName":
                    load_default_view();
                    break;
                case "find_username_using_StoredName":
                    load_default_view();
                    break;
                case "find_username_using_username":
                    load_default_view();
                    break;
                case "insert_data":
                    load_default_view();
                    break;
                case "update_OriginalName_using_OriginalName":
                    load_default_view();
                    break;
                case "update_StoredName_using_StoredName":
                    load_default_view();
                    break;
                case "update_username_using_username":
                    load_default_view();
                    break;
            }
        }

        private async Task load_Selection01()
        {
            var res = await Security_Serv01.isPicker_selected_mobile(picker01);
            if (res.success == true)
            {
                string key = stored_proccedure_array[picker01.SelectedIndex].Trim();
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
            await button02.Navigation.PushAsync(new User_Main_View01());
        }
        private async void button03_clicked(object? sender, EventArgs e)
        {
            await Button_A01.button_translateto(button03);

        }
    }
}