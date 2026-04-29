using System;
using Xamarin.Forms;

namespace Com.Eadent.Dad
{
	public class App
	{
		public static Page GetMainPage ()
		{	
			return new ContentPage { 
				Content = new Label {
					Text = "Hello, Dad (Bernard Duffy), wherever you are. Rest In Peace.",
					VerticalOptions = LayoutOptions.CenterAndExpand,
					HorizontalOptions = LayoutOptions.CenterAndExpand,
				},
			};
		}
	}
}

