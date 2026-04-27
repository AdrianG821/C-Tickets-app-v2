using BCrypt.Net;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace TicketsProject
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public List<string> RolesList { get; set; }

        public LoginPage(string x)
        {
            InitializeComponent();
            if(x == "L")
            {
                LoginTextBlockHeader.Text = "LOGIN PAGE";
                RegisterBtn.Visibility = Visibility.Collapsed;
                AccountNameTextBox.Visibility = Visibility.Collapsed;
                RoleDropDown.Visibility = Visibility.Collapsed;
                RedirectLoginBtn.Visibility = Visibility.Collapsed;

            } else if(x == "R")
            {
                RolesList = new List<string>
                {
                    "TESTER",
                    "DEVELOPER"
                };
                LoginTextBlockHeader.Text = "REGISTER PAGE";
                LoginBtn.Visibility = Visibility.Collapsed;
                RedirectRegisterBtn.Visibility = Visibility.Collapsed;

            }


            this.DataContext = this;
        }

        private void RemovePlaceholder(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (tb.Text == tb.Tag.ToString())
            {
                tb.Text = "";
            }
        }

        private void AddPlaceholder(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;

            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Text = tb.Tag.ToString();
            }
        }

        public bool CheckCorrect(TextBox tb)
        {
            string textTb = tb.Text.ToLower();
            if (string.IsNullOrWhiteSpace(textTb)) return false;
            if (textTb == tb.Tag?.ToString().ToLower()) return false;
            if (textTb.Length < 5) return false;

            return true;
        }

        private void LoginFunction(object sender, RoutedEventArgs e)
        {
            string user = UserNameTextBox.Text;
            bool userCheck = CheckCorrect(UserNameTextBox);

            string password = PasswordTextBox.Password;
            string storedPass = "x";

            int id = 0;

            if (!userCheck || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please complete all the fields!");
                return;
            }

            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string query = @"select id,password from users where username = @user";

                using (var command = new MySqlCommand(query, connection))
                {

                    command.Parameters.AddWithValue("@user", user);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            storedPass = reader["password"].ToString();
                            id = Convert.ToInt32(reader["id"]);
                        }
                    }
                }

                if (id == 0)
                {
                    MessageBox.Show("Username or Password incorrect!");
                    return;
                }


                bool isValid = BCrypt.Net.BCrypt.Verify(password, storedPass);

                if (isValid)
                {
                    Guid token = Guid.NewGuid();
                    DateTime endDate = DateTime.UtcNow.AddHours(2);
                    DateTime startDate = DateTime.UtcNow;


                    long userId = id;


                    string insertGuid = @"insert into tokens (sessionToken,userId,startDate ,endDate ) values (@token,@id,@start,@end)";


                    using var commandGuid = new MySqlCommand(insertGuid, connection);

                    commandGuid.Parameters.AddWithValue("@token", token);
                    commandGuid.Parameters.AddWithValue("@id", userId);
                    commandGuid.Parameters.AddWithValue("@start", startDate);
                    commandGuid.Parameters.AddWithValue("@end", endDate);


                    int rowsAffectedGuid = commandGuid.ExecuteNonQuery();

                    if (rowsAffectedGuid == 0)
                    {
                        MessageBox.Show("Error inserting the token session!");
                        return;
                    }
                    else
                    {
                        SessionManager.SetSession(token.ToString(), endDate);
                    }


                    NavigationService.Navigate(new TicketsList());
                }
                else
                {
                    MessageBox.Show("User/Password incorrect!");
                }

            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void RegisterFunction(object sender, RoutedEventArgs args)
        {
            string user = UserNameTextBox.Text;
            bool userCheck = CheckCorrect(UserNameTextBox);
            string password = PasswordTextBox.Password;
            string name = AccountNameTextBox.Text;
            bool nameCheck = CheckCorrect(AccountNameTextBox);
            string role = RoleDropDown.SelectedItem?.ToString();


            if (!userCheck || string.IsNullOrWhiteSpace(password) || !nameCheck || string.IsNullOrWhiteSpace(role))
            {
                MessageBox.Show("Please complete all the fields!");
                return;
            }


            string hash = BCrypt.Net.BCrypt.HashPassword(password);


            try
            {
                using var connection = Database.GetConnection();
                connection.Open();

                string query = @"select username from users where username = @user";


                using (var command1 = new MySqlCommand(query, connection))
                {
                    command1.Parameters.AddWithValue("@user", user);

                    using (var reader = command1.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            MessageBox.Show("Account already exists");
                            return;
                        }
                    }
                }

                string insert = @"insert into users (username, password, name ,role) values (@username,@pass , @name, @role)";

                using var command2 = new MySqlCommand(insert, connection);

                command2.Parameters.AddWithValue("@username", user);
                command2.Parameters.AddWithValue("@pass", hash);
                command2.Parameters.AddWithValue("@name", name);
                command2.Parameters.AddWithValue("@role", role);

                int rowsAffected = command2.ExecuteNonQuery();

                if(rowsAffected == 0)
                {
                    MessageBox.Show("Registration failed!");
                    return;
                }
                else
                {
                    Guid token = Guid.NewGuid();
                    DateTime endDate = DateTime.UtcNow.AddHours(2);
                    DateTime startDate = DateTime.UtcNow;
                    long userId = command2.LastInsertedId;

                    string insertGuid = @"insert into tokens (sessionToken,userId,startDate ,endDate ) values (@token,@id,@start,@end)";

                    using var commandGuid = new MySqlCommand(insertGuid, connection);

                    commandGuid.Parameters.AddWithValue("@token", token);
                    commandGuid.Parameters.AddWithValue("@id", userId);
                    commandGuid.Parameters.AddWithValue("@start", startDate);
                    commandGuid.Parameters.AddWithValue("@end", endDate);


                    int rowsAffectedGuid = commandGuid.ExecuteNonQuery();
                    
                    if( rowsAffectedGuid == 0)
                    {
                        MessageBox.Show("Error inserting the token session!");
                        return;
                    }
                    else
                    {
                        SessionManager.SetSession(token.ToString(), endDate);
                        string table = role == "TESTER" ? "testers" : "developers";

                        string insert2 = $@"insert into {table} (name) values (@name)";

                        using var command = new MySqlCommand(insert2, connection);
                        command.Parameters.AddWithValue("@name", name);

                        int rowsAffected2 = command.ExecuteNonQuery();

                        if (rowsAffected2 == 0)
                        {
                            MessageBox.Show("Tester/Developer not added");
                        }
                    }

                    MessageBox.Show("Succes!");
                    NavigationService.Navigate(new TicketsList());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void RedirectToRegister(object sender, RoutedEventArgs e) 
        {
            NavigationService.Navigate(new LoginPage("R"));
        }
        private void RedirectToLogin(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage("L"));
        }

    }


}
