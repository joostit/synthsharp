using System;
using System.Collections.Generic;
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

namespace SynthSharpGui
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		private int keys = 28;

		public MainWindow()
		{
			InitializeComponent();
		}

		private Boolean mouseDown;
		private Point cursorPos;
		private Boolean mousePositionValid;


		private void keypad_MouseMove_1(object sender, MouseEventArgs e)
		{
			mouseDown = (Mouse.LeftButton == MouseButtonState.Pressed);

			Point cursor = Mouse.GetPosition(keypad);
			cursorPos = new Point(cursor.X, keypad.RenderSize.Height -cursor.Y);
			mousePositionValid = true;
			updateMouse();
		}


		private void updateMouse()
		{
			if (mouseDown && mousePositionValid)
			{
				int keyNumber = mouseXToKey(cursorPos.X);
				double yVal = Math.Round(mouseYToYPercentage(cursorPos.Y), 1);
				mouseXyLabel.Content = cursorPos.X.ToString() + " - " + cursorPos.Y.ToString();
				keyLabel.Content = keyNumber.ToString() + " (" + keyNumberToName(keyNumber) + ") @" + yVal.ToString() + "%";
			}
			else
			{
				mouseXyLabel.Content = "-";
				keyLabel.Content = "-";
			}
		}

		private void keypad_MouseDown_1(object sender, MouseButtonEventArgs e)
		{
			mouseDown = true;
			updateMouse();
		}

		private void keypad_MouseUp_1(object sender, MouseButtonEventArgs e)
		{
			mouseDown = false;
			updateMouse();
		}

		private void keypad_MouseLeave_1(object sender, MouseEventArgs e)
		{
			mousePositionValid = false;
			updateMouse();
		}

		

		private void Window_Loaded_1(object sender, RoutedEventArgs e)
		{
			drawKeys();
		}


		private void drawKeys()
		{
			keypad.Children.Clear();
			double keySize = getKeyWidth();

			for (int i = 0; i < keys; i++)
			{
				Rectangle rect = new Rectangle();
				rect.Stroke = new SolidColorBrush(Colors.Brown);
				if (isBlackKey(i))
				{
					rect.Fill = new SolidColorBrush(Colors.DarkRed);
				}
				else
				{
					rect.Fill = new SolidColorBrush(Colors.Red);
				}
				rect.Height = keypad.RenderSize.Height;
				rect.Width = keySize;
				Canvas.SetLeft(rect, i * keySize);
				Canvas.SetTop(rect, 0);
				keypad.Children.Add(rect);

				Label label = new Label();
				label.Content = keyNumberToName(i);
				if (isBlackKey(i))
				{
					label.Foreground = new SolidColorBrush(Colors.DarkOrange);
				}
				else
				{
					label.Foreground = new SolidColorBrush(Colors.Orange);
				}
				label.Width = keySize;
				label.HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center;
				label.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
				Canvas.SetTop(label, 20);
				Canvas.SetLeft(label, i * keySize);
				keypad.Children.Add(label);
			}
		}


		/// <summary>
		/// returns the key name for each number
		/// </summary>
		/// <param name="key"></param>
		/// <returns></returns>
		private string keyNumberToName(int key)
		{
			string retVal = "?";
			int absKey = key % 12;

			switch (absKey)
			{
				case 0:
					retVal = "A";
					break;
				case 1:
					retVal = "A♯";
					break;
				case 2:
					retVal = "B";
					break;
				case 3:
					retVal = "C";
					break;
				case 4:
					retVal = "C♯";
					break;
				case 5:
					retVal = "D";
					break;
				case 6:
					retVal = "D♯";
					break;
				case 7:
					retVal = "E";
					break;
				case 8:
					retVal = "F";
					break;
				case 9:
					retVal = "F♯";
					break;
				case 10:
					retVal = "G";
					break;
				case 11:
					retVal = "G♯";
					break;
			}

			return retVal;
		}


		/// <summary>
		/// returns if the provided key is a black key
		/// </summary>
		/// <param name="key">The key. 0 = A</param>
		/// <returns></returns>
		private Boolean isBlackKey(int key)
		{
			int absKey = key % 12;

			switch (absKey)
			{
				case 0:
				case 2:
				case 3:
				case 5:
				case 7:
				case 8:
				case 10:
					return false;

				default:
					return true;
			}
		}


		private int mouseXToKey(double mouseX)
		{
			int key = 0;
			key = (int) (mouseX / getKeyWidth());
			return key;
		}

		private double mouseYToYPercentage(double mouseY)
		{
			return (mouseY / keypad.RenderSize.Height) * 100.0;
		}


		private double getKeyWidth()
		{
			return keypad.RenderSize.Width / keys;
		}

		private void Window_SizeChanged_1(object sender, SizeChangedEventArgs e)
		{
			drawKeys();
		}

	}
}
