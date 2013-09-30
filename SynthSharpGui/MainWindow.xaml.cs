using SynthSharpLib;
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

		private Synth synth;
		private System.Threading.Timer updateTimer;
		private const int touchUpdateInterval = 20;

		private volatile Boolean mouseDown;
		private Point cursorPos;
		private volatile Boolean mousePositionValid;

		private int keys = 76;

		private int? keyboardKey = null;

		public MainWindow()
		{
			InitializeComponent();

			synth = new Synth();

			SettingsGroup.DataContext =synth.settings;
			synth.init();

			updateTimer = new System.Threading.Timer(new System.Threading.TimerCallback(updateTouch), null, 500, touchUpdateInterval);
		}



		private void updateTouch(object state)
		{
			Boolean keydown = (mouseDown && mousePositionValid);
			double amplitude = 0;

			if (keyboardKey != null)
			{
				//synth.updateOutput(true, .99f, keyboardKey.Value);
				synth.noteOn(keyboardKey.Value, .99f);
			}
			else
			{

				if (keydown)
				{
					amplitude = toLogAmplitude(mouseYToYPercentage(cursorPos.Y));
					synth.noteOn((float) mouseXToPitch(cursorPos.X), (float) amplitude);
				}
				else
				{
					synth.noteOff(0);
				}
				//synth.updateOutput(keydown, amplitude, mouseXToPitch(cursorPos.X));
			}
		}


		/// <summary>
		/// Calculates a percentage to logarithmic amplitude, from -96 to 0 dB
		/// </summary>
		/// <param name="percentage"></param>
		/// <returns></returns>
		private double toLogAmplitude(double percentage)
		{
			double maxAtt = 74;
			double dbVal = (((100.0 - percentage) * maxAtt) / 100.0) * -1;
			return Math.Pow(10, dbVal / 20.0);
		}


		private void keypad_MouseMove_1(object sender, MouseEventArgs e)
		{
			mouseDown = (Mouse.LeftButton == MouseButtonState.Pressed);

			Point cursor = Mouse.GetPosition(keypad);
			cursorPos = new Point(cursor.X, keypad.RenderSize.Height - cursor.Y);
			mousePositionValid = true;
			updateLabels();
		}

		private Point getCursorPos()
		{
			Point cursor = Mouse.GetPosition(keypad);
			return new Point(cursor.X, keypad.RenderSize.Height - cursor.Y);
		}

		private bool isMouseValid()
		{
			return (Mouse.LeftButton == MouseButtonState.Pressed);
		}

		private void updateLabels()
		{
			//if (mouseDown && mousePositionValid)
			//{
			//	double mouseX = cursorPos.X;
			//	int keyNumber = mouseXToKey(mouseX);
			//	double pitch = mouseXToPitch(mouseX);

			//	double yVal = Math.Round(mouseYToYPercentage(cursorPos.Y), 1);
			//	mouseXyLabel.Content = mouseX.ToString() + " - " + cursorPos.Y.ToString();
			//	keyLabel.Content = Math.Round(pitch, 2).ToString() + "  (" + keyNumberToName(keyNumber) + ") @" + yVal.ToString() + "%";
			//}
			//else
			//{
			//	mouseXyLabel.Content = "-";
			//	keyLabel.Content = "-";
			//}
		}

		private void keypad_MouseDown_1(object sender, MouseButtonEventArgs e)
		{
			mouseDown = true;
			updateLabels();
		}

		private void keypad_MouseUp_1(object sender, MouseButtonEventArgs e)
		{
			mouseDown = false;
			updateLabels();
		}

		private void keypad_MouseLeave_1(object sender, MouseEventArgs e)
		{
			mousePositionValid = false;
			updateLabels();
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


		private double mouseXToPitch(double mouseX)
		{
			double keyWidth = getKeyWidth();
			double pitch = 0;
			pitch = ((mouseX - (keyWidth / 2.0)) / keyWidth);
			return pitch;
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

		private void Window_PreviewKeyDown_1(object sender, KeyEventArgs e)
		{
			keyboardKey = getKeyByKeyboardKey(e.Key);
		}


		private int? getKeyByKeyboardKey(Key key)
		{
			switch (key)
			{
				case Key.Z:		// C
					return 39;
				case Key.S:		// C#
					return 40;
				case Key.X:		// D
					return 41;
				case Key.D:		// D#
					return 42;
				case Key.C:		// E
					return 43;
				case Key.V:		// F
					return 44;
				case Key.G:		// F#
					return 45;
				case Key.B:		// G
					return 46;
				case Key.H:		// G#
					return 47;
				case Key.N:		// A
					return 48;
				case Key.J:		// A#
					return 49;
				case Key.M:		// B
					return 50;
				case Key.OemComma:		// C
					return 51;
				case Key.L:		// C #
					return 52;
				case Key.OemPeriod:		// D
					return 53;
				case Key.OemSemicolon:	// D #
					return 54;
				case Key.OemQuestion:	// E
					return 55;
				default:
					return null;
			}
		}

		private void Window_PreviewKeyUp_1(object sender, KeyEventArgs e)
		{
			int? pressed = getKeyByKeyboardKey(e.Key);

			if (pressed != null)
			{
				if (keyboardKey != null)
				{
					if (keyboardKey.Value == pressed.Value)
					{
						keyboardKey = null;
					}
				}
			}
		}

		private void Window_Closing_1(object sender, System.ComponentModel.CancelEventArgs e)
		{
			synth.Dispose();
		}



	}
}
