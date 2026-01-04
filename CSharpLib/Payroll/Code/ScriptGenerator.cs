using CefSharp;

namespace M3.Payroll
{
  public class ScriptGenerator
  {
    private const string Output_Prefix = "__Flag_";


    private string ClickAScript = @"var items = document.getElementsByClassName('btn btn-primary');for(var idx=0;idx <items.length;idx++){var item = items[idx];if(item.tagName==='A'){item.click();console.log('__Flag_A');}}";
    private string ClickNextScript = @"var items = document.getElementsByClassName('navigation_button next btn btn-primary');for(var idx=0;idx <items.length;idx++){var item = items[idx];if(item.tagName==='BUTTON'){item.click();console.log('__Flag_BUTTON');}}";

    private PayrollInfo m_info;
    public ScriptGenerator(PayrollInfo info)
    {
      m_info = info;
    }

    private string GenClickButton(string buttonText)
    {
      string script = @"
	var buttons = document.getElementsByClassName('btn');
	for(var idx=0;idx<buttons.length;idx++){
    let btn = buttons[idx];
		if(btn.textContent.trim().toLowerCase() === '##BTN_TEXT##'.trim().toLowerCase()){
			btn.click();
			break;
		}
	}";
      script = script.Replace("##BTN_TEXT##", buttonText);

      return script;
    }

    private string GenConsoleLog(string text)
    {
      var command = Output_Prefix + text;
      return @"console.log('" + command + "');";
    }

    private string GenScriptToFillEmployeeInformation(PayrollInfo info)
    {
      string script = string.Empty;
      script += @"var formElements = document.getElementsByClassName('form-control');";
      script += @"if(formElements.length===7){";
      script += @"document.getElementsByClassName('form-control')[0].value = " + string.Format("'{0}';", info.EmployeeName);
      script += @"document.getElementsByClassName('form-control')[0].dispatchEvent(new Event('input', {bubbles:true}));";
      script += @"document.getElementsByClassName('form-control')[1].value = " + string.Format("'{0}';", info.EmployerName);
      script += @"document.getElementsByClassName('form-control')[1].dispatchEvent(new Event('input', {bubbles:true}));";
      script += GenFunctionSelectOption();
      script += GenSelectOption(2, info.Province);
      script += GenSelectOption(3, info.PayPeriodFrequency);
      script += GenSelectOption(4, info.DateTime.Year.ToString());
      script += GenSelectOption(5, info.DateTime.Month.ToString("00"));
      script += GenSelectOption(6, info.DateTime.Day.ToString("00"));
      script += GenClickButton("Next");
      script += GenConsoleLog("FILLINFO") + "}";

      return script;
    }

    private string GenFunctionSelectOption()
    {
      string script = @"
const changeSelected = (sectionNumber, optionValue) => {
  let formControl = document.getElementsByClassName('form-control');
  if(formControl.length>sectionNumber){
    formControl[sectionNumber].value = optionValue;
    let $options = formControl[sectionNumber].children;
	  for(var idx=0;idx<$options.length;idx++){
		  let option = $options[idx];
		  if(option.tagName == 'OPTION' && option.value === optionValue){
         option.selected = true;
          break;
    }else{
        let opGroup = option.children;
        for(var idxG=0;idxG<opGroup.length;idxG++){
          let op = opGroup[idxG];
          if(op.tagName == 'OPTION' && op.value === optionValue){
            op.selected = true;
            break;
		      }
}
      }
	  formControl[sectionNumber].dispatchEvent(new Event('change'));
	  }
  }
};
";
      return script;
    }

    private string GenSelectOption(int sectionNumber, string optionValue)
    {
      string script = $"changeSelected('{sectionNumber}','{optionValue}');";
      return script;
    }

    private string GenScriptToFillAmount(PayrollInfo info)
    {
      string script = string.Empty;
      double vacationPay = info.PayAmount * 0.04;
      script += @"var salaryForms = document.getElementsByClassName('form-control');";
      script += @"if(salaryForms.length===2){";
      script += @"document.getElementsByClassName('form-control')[0].value = " + string.Format("\"{0}\";", info.PayAmount.ToString("N2"));
      script += @"document.getElementsByClassName('form-control')[0].dispatchEvent(new Event('input', {bubbles:true}));";
      script += @"document.getElementsByClassName('form-control')[1].value = " + string.Format("\"{0}\";", vacationPay.ToString("N2"));
      script += @"document.getElementsByClassName('form-control')[1].dispatchEvent(new Event('input', {bubbles:true}));";
      script += GenClickButton("Next");
      script += GenConsoleLog("FILLAMOUNT") + "}";

      return script;
    }

    private string GenScriptClickCalculate()
    {
      string script = string.Empty;
      script += GenClickButton("Calculate");
      script += GenConsoleLog("CALCULATE");

      return script;
    }

    private string GenDownloadEEPDF()
    {
      string script = string.Empty;
      script += GenClickButton("View results in PDF");
      //script += GenClickButton("View combined results in PDF");
      script += GenConsoleLog("DOWNLOAD_EEPDF");

      return script;
    }
    private string GenDownloadERPDF()
    {
      string script = string.Empty;
      script += GenClickButton("View combined results in PDF");
      script += GenConsoleLog("DOWNLOAD_ERPDF");

      return script;
    }

    public string GenScript(string result)
    {
      string currentScript = string.Empty;
      var TagNameExpected = result?.Replace(Output_Prefix, "");
      if (TagNameExpected.Contains("payroll-deductions-online-calculator.html"))
      {
        currentScript = ClickAScript;
      }
      else if (TagNameExpected.Contains("entry"))
      {
        currentScript = ClickNextScript;
      }
      else if (TagNameExpected.Contains("step1"))
      {
        currentScript = GenScriptToFillEmployeeInformation(m_info);
      }
      else if (TagNameExpected.Contains("step2"))
      {
        currentScript = GenScriptToFillAmount(m_info);
      }
      else if (TagNameExpected.Contains("step3"))
      {
        currentScript = GenScriptClickCalculate();
      }
      else if (TagNameExpected.Contains("results"))
      {
        currentScript = GenDownloadEEPDF();
      }
      else if (TagNameExpected == "DOWNLOAD_EEPDF")
      {
        currentScript = GenDownloadERPDF();
      }
      else if (TagNameExpected == "DOWNLOAD_ERPDF")
      {
        currentScript = "";
      }

      return currentScript;
    }

    private void ConsoleMesssage(object sender, ConsoleMessageEventArgs e)
    {
      if (e.Level == LogSeverity.Info && e.Message.StartsWith(Output_Prefix))
      {

      }
      else
      {
        var A = e.Message;
      }
      if (e.Level == LogSeverity.Error)
      {
        var A = e.Message;
      }
    }
  }
}
