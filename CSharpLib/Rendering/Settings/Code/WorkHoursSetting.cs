using M3.Dal.Entity;
using M3.Dal.Harness;
using M3.Email;
using M3.Payroll;
using M3.Rendering.Ordering;
using M3.Rendering.Tools;
using M3.SystemSettings;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Xceed.Wpf.Toolkit;

namespace M3.Rendering.Settings
{
    public class WorkHoursSetting
    {
        private ScrollViewer fContentScrol;
        private StackPanel fFrame;
        private ComboBox fCMBEmployeesLookup;
        private Dictionary<string, DAL_EN_Employees> fEmployLookup;
        private string fSelectedEmployee = string.Empty;
        private StackPanel fWorkHoursItems;
        private DatePicker fStartPicker;
        private DatePicker fEndPicker;
        private StackPanel fDetailsPnl;
        private TimePicker fStartTime;
        private TimePicker fEndTime;

        public WorkHoursSetting(StackPanel aDetailsPnl)
        {
            fContentScrol = new ScrollViewer();
            fFrame = new StackPanel();
            fContentScrol.Content = fFrame;
            fEmployLookup = new Dictionary<string, DAL_EN_Employees>();
            fDetailsPnl = aDetailsPnl;
        }

        public ScrollViewer Rendering()
        {
            fCMBEmployeesLookup = new ComboBox();
            fCMBEmployeesLookup.IsEditable = true;
            //fCMBEmployeesLookup.Height = 30;
            fCMBEmployeesLookup.FontSize = 16;
            fCMBEmployeesLookup.LayoutTransform = new ScaleTransform(1.5, 1.5);
            using (DalHarness harness = new DalHarness())
            {
                DAL_EN_Employees em = new DAL_EN_Employees();
                FilterOption filter = new FilterOption() { Field = em.IsActive, OPBefore = FieldOperator.And, Operator = FieldOperator.Equal };
                filter.Field.ValueAsString = "true";
                List<DalEntity> employees = harness.ReadEntities(em, new List<FilterOption>() { filter });
                DAL_EN_Employees all = new DAL_EN_Employees() { Key = DalConst.KEY_UNDEFINED };
                all.NAME.Value = "All";
                employees.Insert(0, all);

                fEmployLookup = employees.ToDictionary(x => x.Fields["NAME"].ValueAsString, x => x as DAL_EN_Employees);
                fCMBEmployeesLookup.ItemsSource = fEmployLookup.Keys;
                fCMBEmployeesLookup.SelectionChanged += Selection_Changed;
                fCMBEmployeesLookup.KeyDown += KeyDown_Event;

                Button updateBtn = new Button() { Content = "Show Details" };
                updateBtn.Click += Update_Click;

                List<GridInfo> employeeInfos = new List<GridInfo>();
                employeeInfos.Add(new GridInfo() { Component = fCMBEmployeesLookup, Width = 2 });
                employeeInfos.Add(new GridInfo() { Component = updateBtn });

                fFrame.Children.Add(Gen_Grid.RenderGrid(employeeInfos));

                fStartPicker = new DatePicker();
                fStartPicker.SelectedDate = DateTime.Today;
                fStartPicker.SelectedDateChanged += StartPicker_Changed;
                fStartPicker.LayoutTransform = new ScaleTransform(1.5, 1.5);
                fEndPicker = new DatePicker();
                fEndPicker.SelectedDate = DateTime.Today;
                fEndPicker.LayoutTransform = new ScaleTransform(1.5, 1.5);

                List<GridInfo> dateInfos = new List<GridInfo>();
                dateInfos.Add(new GridInfo() { Component = fStartPicker });
                dateInfos.Add(new GridInfo() { Component = fEndPicker });
                fFrame.Children.Add(Gen_Grid.RenderGrid(dateInfos));

                //empty 
                List<GridInfo> emptyInfos = new List<GridInfo>();
                emptyInfos.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, Height = 30 } });
                fFrame.Children.Add(Gen_Grid.RenderGrid(emptyInfos));


                //time
                List<GridInfo> timeInfos = new List<GridInfo>();
                fStartTime = new TimePicker();
                fStartTime.StartTime = new TimeSpan(7, 0, 0);
                fStartTime.TimeInterval = new TimeSpan(0, 15, 0);
                fStartTime.ValueChanged += StartTime_Changed;
                fStartTime.LayoutTransform = new ScaleTransform(1.5, 1.5);

                fEndTime = new TimePicker();
                fEndTime.StartTime = new TimeSpan(7, 0, 0);
                fEndTime.TimeInterval = new TimeSpan(0, 15, 0);
                fEndTime.LayoutTransform = new ScaleTransform(1.5, 1.5);
                timeInfos.Add(new GridInfo() { Component = fStartTime });
                timeInfos.Add(new GridInfo() { Component = fEndTime });
                Button Add = new Button() { Content = "Add", Height = 30 };
                Add.Click += Add_Click;
                timeInfos.Add(new GridInfo() { Component = Add });

                fFrame.Children.Add(Gen_Grid.RenderGrid(timeInfos));

                //empty 
                List<GridInfo> emptyInfos1 = new List<GridInfo>();
                emptyInfos1.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, Height = 30 } });
                fFrame.Children.Add(Gen_Grid.RenderGrid(emptyInfos1));


                List<GridInfo> calcInfos = new List<GridInfo>();
                Button calcBtn = new Button() { Content = "Calculate Tips and Payments" };
                calcBtn.Click += Calculate_Tips_Payments_Click;
                calcInfos.Add(new GridInfo() { Component = calcBtn, Width = 2 });
                calcInfos.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, Height = 30 } });
                fFrame.Children.Add(Gen_Grid.RenderGrid(calcInfos));



                fWorkHoursItems = new StackPanel();
                fFrame.Children.Add(fWorkHoursItems);

                return fContentScrol;
            }
        }


        private void StartTime_Changed(object aSender, RoutedEventArgs events)
        {
            TimePicker start = aSender as TimePicker;
            if (start.Value != null && start.Value.Value != null)
            {
                fEndTime.StartTime = new TimeSpan(start.Value.Value.Hour, start.Value.Value.Minute, 0);
            }
        }

        private void StartPicker_Changed(object aSender, RoutedEventArgs events)
        {
            DatePicker start = aSender as DatePicker;
            fEndPicker.SelectedDate = start.SelectedDate;
        }

        private void Add_Click(object aSender, RoutedEventArgs events)
        {
            if (string.IsNullOrEmpty(fSelectedEmployee) || fStartTime.Value == null || fEndTime.Value == null)
                return;

            using (DalHarness harness = new DalHarness())
            {
                BLP_WorkHours logic = new BLP_WorkHours();
                DAL_EN_Employees emp = logic.GetEmployeeByName(fSelectedEmployee);
                if (emp.PKEY.Value == DalConst.KEY_UNDEFINED)
                    return;

                DateTime startDate = fStartPicker.SelectedDate.Value;
                while (startDate.CompareTo(fEndPicker.SelectedDate.Value) <= 0)
                {
                    DAL_EN_WorkHours hour = new DAL_EN_WorkHours();
                    hour.ID_EMPLOYEES.Value = emp.PKEY.Value;
                    hour.DATE.Value = startDate;
                    hour.START_TIME.Value = new DateTime(startDate.Year, startDate.Month, startDate.Day, fStartTime.Value.Value.Hour, fStartTime.Value.Value.Minute, 0);
                    hour.END_TIME.Value = new DateTime(startDate.Year, startDate.Month, startDate.Day, fEndTime.Value.Value.Hour, fEndTime.Value.Value.Minute, 0);
                    harness.Insert(hour);

                    startDate = startDate.AddDays(1);
                }
                fStartTime.Value = null;
                fEndTime.Value = null;
            }
        }

        private void RenderingDateTime(DateTime aStart, DateTime anEnd, StackPanel aPanel)
        {

            List<GridInfo> titleInfos = new List<GridInfo>();
            titleInfos.Add(new GridInfo() { Component = new TextBlock() { Text = aStart.ToShortDateString(), FontSize = 15 }, Height = 30 });
            titleInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "-" } });
            titleInfos.Add(new GridInfo() { Component = new TextBlock() { Text = anEnd.ToShortDateString(), FontSize = 15 } });
            titleInfos.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty, Width = 6 } });
            aPanel.Children.Add(Gen_Grid.RenderGrid(titleInfos));
        }

        private bool RenderingEmployeeDetails(StackPanel aPanel, string anEmployee, DateTime aStart, DateTime anEnd, bool ShowDate = true)
        {
            BLP_WorkHours logic = new BLP_WorkHours();
            List<DAL_EN_WorkHours> hours = logic.GetEmployeeWorkHours(anEmployee, aStart, anEnd);
            if (hours.Count > 0)
            {
                if (ShowDate)
                {
                    RenderingDateTime(aStart, anEnd, aPanel);
                    aPanel.Children.Add(Gen_Grid.GenEmptyRow(20));
                }

                aPanel.Children.Add(Gen_Grid.RenderGrid(new List<GridInfo>() { new GridInfo() { Component = new TextBlock() { Text = anEmployee } } }));

                List<GridInfo> headerInfos = new List<GridInfo>();
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Date" } });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Start Time" } });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "End Time" } });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Hours" } });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = string.Empty } });

                aPanel.Children.Add(Gen_Grid.RenderGrid(headerInfos));

                hours.Sort((T1, T2) => T1.DATE.Value.CompareTo(T2.DATE.Value));
                double totalHours = 0;
                int rowIndex = 0;
                foreach (DAL_EN_WorkHours hour in hours)
                {
                    List<GridInfo> hourInfos = new List<GridInfo>();
                    TimeSpan span = hour.END_TIME.Value - hour.START_TIME.Value;
                    hourInfos.Add(new GridInfo() { Component = new TextBlock() { Text = hour.DATE.Value.ToShortDateString() } });
                    hourInfos.Add(new GridInfo() { Component = new TextBlock() { Text = hour.START_TIME.Value.ToShortTimeString() } });
                    hourInfos.Add(new GridInfo() { Component = new TextBlock() { Text = hour.END_TIME.Value.ToShortTimeString() } });
                    hourInfos.Add(new GridInfo() { Component = new TextBlock() { Text = span.TotalHours.ToString() } });
                    hourInfos.Add(new GridInfo() { Component = new BTN_EntityRemove(hour, RefreshDetails) });
                    aPanel.Children.Add(Gen_Grid.RenderGrid(hourInfos, rowIndex++));
                    totalHours += span.TotalHours;
                }

                List<GridInfo> totalInfos = new List<GridInfo>();
                totalInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Total Work Hours:" } });
                totalInfos.Add(new GridInfo() { Component = new TextBlock() { Text = totalHours.ToString() } });
                aPanel.Children.Add(Gen_Grid.RenderGrid(totalInfos));

                return true;
            }

            return false;
        }

        private void RenderingDetails()
        {
            fDetailsPnl.Children.Clear();
            if (!string.IsNullOrEmpty(fSelectedEmployee) && fStartPicker.SelectedDate.HasValue && fEndPicker.SelectedDate.HasValue && fStartPicker.SelectedDate.Value.CompareTo(fEndPicker.SelectedDate.Value) <= 0)
            {
                if (fSelectedEmployee == "All")
                {
                    bool showDate = true;
                    //int idx = 0;
                    foreach (string empName in fEmployLookup.Keys.Skip(1))
                    {
                        bool result = RenderingEmployeeDetails(fDetailsPnl, empName, fStartPicker.SelectedDate.Value, fEndPicker.SelectedDate.Value, showDate);
                        if (result)
                        {
                            fDetailsPnl.Children.Add(Gen_Grid.GenEmptyRow(20));
                            showDate = false;
                        }
                    }
                }
                else
                {
                    RenderingEmployeeDetails(fDetailsPnl, fSelectedEmployee, fStartPicker.SelectedDate.Value, fEndPicker.SelectedDate.Value);
                }
            }
        }

        private void RefreshDetails(object sender, RoutedEventArgs e)
        {
            RenderingDetails();
        }

        private void Update_Click(object sender, RoutedEventArgs e)
        {
            RenderingDetails();
        }

        private void RenderingCalcDetails()
        {
            fDetailsPnl.Children.Clear();
            if (fStartPicker.SelectedDate.HasValue && fEndPicker.SelectedDate.HasValue && fStartPicker.SelectedDate.Value.CompareTo(fEndPicker.SelectedDate.Value) <= 0)
            {
                BLP_WorkHours logic = new BLP_WorkHours();
                List<EmployeeTipAndWorkHours> empCalcs = logic.CalcTipsAndPayment(fStartPicker.SelectedDate.Value, fEndPicker.SelectedDate.Value);

                RenderingDateTime(fStartPicker.SelectedDate.Value, fEndPicker.SelectedDate.Value, fDetailsPnl);

                List<GridInfo> headerInfos = new List<GridInfo>();
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Employee", FontSize = 15 }, Width = 1.3, Height = 30 });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Work Hours", FontSize = 15 } });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Tips", FontSize = 15 } });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() { Text = "Payements", FontSize = 15 } });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() });
                headerInfos.Add(new GridInfo() { Component = new TextBlock() });

                fDetailsPnl.Children.Add(Gen_Grid.RenderGrid(headerInfos));

                int idx = 0;
                foreach (EmployeeTipAndWorkHours empCalc in empCalcs)
                {
                    List<GridInfo> empCalcInfos = new List<GridInfo>();
                    empCalcInfos.Add(new GridInfo() { Component = new TextBlock() { Text = empCalc.Employee.NAME.Value, FontSize = 15 }, Width = 1.3, Height = 30 });
                    empCalcInfos.Add(new GridInfo() { Component = new TextBlock() { Text = empCalc.Hours.ToString("#.##"), FontSize = 15 } });
                    empCalcInfos.Add(new GridInfo() { Component = new TextBlock() { Text = empCalc.Tips.ToString("#.##"), FontSize = 15 } });
                    empCalcInfos.Add(new GridInfo() { Component = new TextBlock() { Text = empCalc.Wage.ToString("#.##"), FontSize = 15 } });

                    //generating Payroll PDF
                    Button GenPayroll = new Button() { Content = "Generate Payroll", Height = 30 };
                    GenPayroll.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
                    GenPayroll.Background = new SolidColorBrush(Colors.LightBlue);
                    GenPayroll.Click += GeneratePayroll;
                    GenPayroll.DataContext = empCalc;
                    empCalcInfos.Add(new GridInfo() { Component = GenPayroll });

                    //sending email
                    Button sendEmail = new Button() { Content = "Send Payroll", Height = 30 };
                    sendEmail.Style = Application.Current.Resources["MenuCatRoundButton"] as Style;
                    sendEmail.Background = new SolidColorBrush(Colors.LightPink);
                    sendEmail.Click += SendEmail;
                    sendEmail.DataContext = empCalc;
                    empCalcInfos.Add(new GridInfo() { Component = sendEmail });

                    fDetailsPnl.Children.Add(Gen_Grid.RenderGrid(empCalcInfos, idx++));
                    fDetailsPnl.Children.Add(Gen_Grid.GenEmptyRow(15));
                }
            }
        }

        private Dictionary<string, string> m_payrollFiles = new Dictionary<string, string>();
        private Dictionary<string, Button> m_payrollFileButtons = new Dictionary<string, Button>();
        private object payrollFileLock = new object();

        private void GeneratePayroll(object sender, RoutedEventArgs e)
        {
            if (sender is Button)
            {
                Button btn = sender as Button;
                btn.Background = new SolidColorBrush(Colors.LightYellow);
                EmployeeTipAndWorkHours empCalc = btn.DataContext as EmployeeTipAndWorkHours;
                m_payrollFileButtons[empCalc.Employee.NAME.Value] = btn;

                PayrollInfo info = new PayrollInfo() { DateTime = DateTime.Now, EmployeeName = empCalc.Employee.NAME.Value, EmployerName = POSSettings.CompanyName, PayAmount = empCalc.Wage };
                PayrollManager payroll = new PayrollManager(info);
                payroll.OnDownloadFinished += OnDownloadFinish;
                if (!payroll.GeneratePayroll())
                {
                    btn.Background = new SolidColorBrush(Colors.Red);
                    payroll.Dispose();
                }
            }
        }

        private void OnDownloadFinish(object sender, EventArgs e)
        {
            if (sender is PayrollManager)
            {
                var payrollManager = sender as PayrollManager;
                PayrollInfo info = payrollManager.GetPayrollInfo();
                lock (payrollFileLock)
                {
                    foreach (var file in payrollManager.GetDownloadHandler().FilesDownloaded)
                    {
                        if (file.Contains("(EE)"))
                        {
                            m_payrollFiles[info.EmployeeName] = file;
                            Button btn;
                            if (m_payrollFileButtons.TryGetValue(info.EmployeeName, out btn))
                            {
                                Application.Current.Dispatcher.Invoke((Action)(() =>
                                {
                                    btn.Background = new SolidColorBrush(Colors.LightGreen);
                                }));
                            }
                        }
                    }
                }
                PayrollManager manager = sender as PayrollManager;
                manager.Dispose();
            }
        }

        private void SendEmail(object sender, RoutedEventArgs e)
        {
            if (sender is Button)
            {
                Button btn = sender as Button;
                btn.Background = new SolidColorBrush(Colors.LightYellow);
                EmployeeTipAndWorkHours empCalc = btn.DataContext as EmployeeTipAndWorkHours;
                PayrollEmailInfo info = new PayrollEmailInfo()
                {
                    Employee = empCalc.Employee,
                    Hours = empCalc.Hours,
                    PayStart = fStartPicker.SelectedDate.Value,
                    PayEnd = fEndPicker.SelectedDate.Value
                };

                string payrolFile = string.Empty;
                if (m_payrollFiles.TryGetValue(empCalc.Employee.NAME.Value, out payrolFile))
                {
                    info.AttachedFilePath = payrolFile;
                    SendEmail email = new SendEmail(info);
                    if (email.Send())
                    {
                        btn.Background = new SolidColorBrush(Colors.LightGreen);
                    }
                    else
                    {
                        btn.Background = new SolidColorBrush(Colors.Red);
                    }
                }
                else
                {
                    btn.Background = new SolidColorBrush(Colors.Red);
                }
            }
        }

        private void Calculate_Tips_Payments_Click(object sender, RoutedEventArgs e)
        {
            RenderingCalcDetails();
        }

        private void KeyDown_Event(object sender, KeyEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;

            List<string> filteredSource = new List<string>(fEmployLookup.Keys).FindAll(x => x.Contains(cmb.Text));
            cmb.ItemsSource = filteredSource;
        }


        private void Selection_Changed(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cmb = sender as ComboBox;
            if (cmb != null && cmb.SelectedItem != null)
            {
                fSelectedEmployee = cmb.SelectedItem.ToString();
                fDetailsPnl.Children.Clear();
            }
        }
    }
}
