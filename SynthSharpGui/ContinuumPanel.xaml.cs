using SynthSharpLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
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
	/// Interaction logic for ContinuumPanel.xaml
	/// </summary>
	public partial class ContinuumPanel : UserControl, INotifyPropertyChanged
	{
		private float lastKey = 0;
		private Boolean noteCurrentlyOn;

		private bool quantization = true;
		public Boolean Quantization
		{
			get
			{
				return quantization;
			}
			set
			{
				quantization = value;
				raisePropertyChanged("Quantization");
			}
		}

		private int quantizationTime = 1000;

		public int QuantizationTime
		{
			get
			{
				return quantizationTime;
			}
			set
			{
				quantizationTime = value;
				raisePropertyChanged("QuantizationTime");
			}
		}


		Stopwatch qWatch = new Stopwatch();
		double qKey;

		private IMidiTarget synth;

		private System.Threading.Timer updateTimer;
		private const int touchUpdateInterval = 10;

		private volatile Boolean mouseDown;
		private Point cursorPos;
		private volatile Boolean mousePositionValid;

		private ControllerParams previousControls = new ControllerParams();

		private int keys = 76;

		private int? keyboardKey = null;


		public ContinuumPanel()
		{
			InitializeComponent();
			this.Focusable = true;
			updateTimer = new System.Threading.Timer(new System.Threading.TimerCallback(updateTouch), null, 500, touchUpdateInterval);
		}

		private void raisePropertyChanged(string name)
		{
			if (PropertyChanged != null)
			{
				PropertyChanged(this, new PropertyChangedEventArgs(name));
			}
		}

		public void setSynth(IMidiTarget target)
		{
			synth = target;
		}



		private void updateTouch(object state)
		{
			if (synth != null)
			{
				ControllerParams currentControls = new ControllerParams();

				if (keyboardKey != null)
				{
					currentControls.Amplitude = .9999f;
					currentControls.Enabled = true;
					currentControls.Key = keyboardKey.Value;
				}
				else
				{
					Boolean keydown = (mouseDown && mousePositionValid);
					currentControls.Amplitude = (float)toLogAmplitude(mouseYToYPercentage(cursorPos.Y));
					currentControls.Enabled = keydown;
					currentControls.Key = (float)mouseXToPitch(cursorPos.X);
				}

				ControllerParams correctedControls = getCorrectedControllParams(currentControls);

				if (correctedControls.Enabled)
				{

					if (!noteCurrentlyOn)
					{
						synth.noteOn((float)correctedControls.Key, correctedControls.Amplitude);
						noteCurrentlyOn = true;
					}
					else
					{
						synth.noteChange(lastKey, (float)correctedControls.Key, correctedControls.Amplitude);
					}
					lastKey = (float) correctedControls.Key;

				}
				else
				{
					if (noteCurrentlyOn)
					{
						synth.noteOff(0);
						noteCurrentlyOn = false;
					}
				}
			}
		}


		private ControllerParams getCorrectedControllParams(ControllerParams currentControls)
		{
			ControllerParams newCtrl = new ControllerParams();

			newCtrl.Enabled = currentControls.Enabled;
			newCtrl.Amplitude = currentControls.Amplitude;
			newCtrl.Key = currentControls.Key;

			if (!currentControls.Enabled || !quantization)
			{
				previousControls = newCtrl;
				return newCtrl;
			}

			if (!previousControls.Enabled && currentControls.Enabled)	// first time key press
			{
				newCtrl.Key = Math.Round(currentControls.Key);	// Snap to whole key
				qWatch.Restart();
				qKey = newCtrl.Key;
			}

			if (previousControls.Enabled && currentControls.Enabled)	// Key is still being pressed
			{
				double qTime = qWatch.ElapsedMilliseconds;	// Time time since the key was pressed
				if (qTime < quantizationTime)
				{
					double difference = currentControls.Key - qKey;
					double correction = (quantizationTime - qTime) * (difference / quantizationTime);
					newCtrl.Key = currentControls.Key - correction;
				}
				else
				{
					newCtrl.Key = currentControls.Key;
				}
			}

			previousControls = newCtrl;
			return newCtrl;
		}


		private void UserControl_Loaded_1(object sender, RoutedEventArgs e)
		{
			drawKeys();
			this.Focus();
		}


		private void keypad_MouseMove_1(object sender, MouseEventArgs e)
		{
			mouseDown = (Mouse.LeftButton == MouseButtonState.Pressed);

			Point cursor = Mouse.GetPosition(keypad);
			cursorPos = new Point(cursor.X, keypad.RenderSize.Height - cursor.Y);
			mousePositionValid = true;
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

		private void keypad_MouseDown_1(object sender, MouseButtonEventArgs e)
		{
			this.Focus();
			mouseDown = true;
		}

		private void keypad_MouseUp_1(object sender, MouseButtonEventArgs e)
		{
			mouseDown = false;
		}

		private void keypad_MouseLeave_1(object sender, MouseEventArgs e)
		{
			mousePositionValid = false;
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
				rect.Margin = new Thickness(0);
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
				label.FontSize = 8;
				label.Margin = new Thickness(0);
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
			key = (int)(mouseX / getKeyWidth());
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

		private void UserControl_SizeChanged_1(object sender, SizeChangedEventArgs e)
		{
			drawKeys();
		}


		private int? getKeyByKeyboardKey(Key key)
		{
			switch (key)
			{
				case Key.Q:		// C
					return 3;
				case Key.D2:	// C#
					return 4;
				case Key.W:		// D
					return 5;
				case Key.D3:	// D#
					return 6;
				case Key.E:		// E
					return 7;
				case Key.R:		// F
					return 8;
				case Key.D5:	// F#
					return 9;
				case Key.T:		// G
					return 10;
				case Key.D6:	// G#
					return 11;
				case Key.Y:		// A
					return 12;
				case Key.D7:	// A#
					return 13;
				case Key.U:		// B
					return 14;
				case Key.I:		// C
					return 15;
				case Key.D9:	// C#
					return 16;
				case Key.O:		// D
					return 17;
				case Key.D0:	// D#
					return 18;
				case Key.P:		// E
					return 19;
				case Key.OemOpenBrackets:		// F
					return 20;
				case Key.OemPlus:	//F#
					return 21;
				case Key.OemCloseBrackets:	// G
					return 22;

				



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


		public event PropertyChangedEventHandler PropertyChanged;

		private void UserControl_PreviewKeyDown_1(object sender, KeyEventArgs e)
		{
			keyboardKey = getKeyByKeyboardKey(e.Key);
			if (keyboardKey != null)
			{
				e.Handled = true;
			}
		}

		private void UserControl_PreviewKeyUp_1(object sender, KeyEventArgs e)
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

	}
}
