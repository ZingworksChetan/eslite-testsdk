using Core.Core.Browser;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace ESLite_TestSDK.Utilities
{

    public class WindowManager
    {
        private string _parentWindow;

        public void RecordParent()
        {
            _parentWindow = Browser.WebDriver.CurrentWindowHandle;
        }

        public void SwitchToNewTab()
        {
            // ensure parent is recorded
            if (string.IsNullOrEmpty(_parentWindow))
                _parentWindow = Browser.WebDriver.CurrentWindowHandle;

            var handles = Browser.WebDriver.WindowHandles;
            if (handles.Count <= 1)
            {
                // wait/throw/log as appropriate
                throw new InvalidOperationException("No additional window available to switch to.");
            }

            // pick a handle that is not the parent
            var newHandle = handles.FirstOrDefault(h => h != _parentWindow) ?? handles.Last();
            Browser.WebDriver.SwitchTo().Window(newHandle);
        }

        public void CloseCurrentTabAndSwitchBack()
        {
            // close current tab first
            Browser.WebDriver.Close();

            // prefer switching back to explicitly recorded parent if it still exists
            var handles = Browser.WebDriver.WindowHandles;
            if (!string.IsNullOrEmpty(_parentWindow) && handles.Contains(_parentWindow))
            {
                Browser.WebDriver.SwitchTo().Window(_parentWindow);
                return;
            }

            // fall back to any remaining handle (last or first)
            if (handles.Count > 0)
                Browser.WebDriver.SwitchTo().Window(handles.Last());
            else
                throw new InvalidOperationException("No window handles available after closing current window.");
        }
    }
    //public class WindowManager
    //{
    //    //private readonly IWebDriver _driver;
    //    //private string _parentWindow;

    //    //public WindowManager(IWebDriver driver)
    //    //{
    //    //    _driver = driver ?? throw new ArgumentNullException(nameof(driver));
    //    //}

    //    public void SwitchToNewTab()
    //    {
    //        //_parentWindow = _driver.CurrentWindowHandle;    
    //        //var wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    //        //wait.Until(d => d.WindowHandles.Count > 1);

    //        //foreach (string handle in _driver.WindowHandles)
    //        //{
    //        //    if (handle != _parentWindow)
    //        //    {
    //        //        _driver.SwitchTo().Window(handle);
    //        //        break;
    //        //    }
    //        //}

    //        Browser.WebDriver.SwitchTo().Window(Browser.WebDriver.WindowHandles[1]);  //Switch to the most recently opened tab/window
    //    }

    //    public void CloseCurrentTabAndSwitchBack()
    //    {
    //        // Close current tab/window (does not quit the entire session)
    //        Browser.WebDriver.Close();
    //        //_driver.SwitchTo().Window(_parentWindow);
    //        //Switch back to the most recently used tab/window (which should be the original one if only one new tab was opened)
    //        Browser.WebDriver.SwitchTo().Window(Browser.WebDriver.WindowHandles[1]);
    //    }
    //}
}
