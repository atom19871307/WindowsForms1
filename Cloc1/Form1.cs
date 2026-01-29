using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cloc1
{
	public partial class MainForm1 : Form
	{
		public MainForm1()
		{
			InitializeComponent();
		}

		private void timer_Tick(object sender, EventArgs e)
		{
			labelTime.Text = DateTime.Now.ToString
				(
				"hh:mm:ss tt",
				System.Globalization.CultureInfo.InvariantCulture
				);
			if (checkBoxShowDate.Checked)
				labelTime.Text += $"\n{DateTime.Now.ToString("yyyy.MM.dd")}";
			// Если checkBoxShowWeekday отмечен, добавляем день недели к тексту labelTime
			if (checkBoxShowWeekday.Checked)
			{
				// Получаем текущую дату и время, и извлекаем из него день недели
				labelTime.Text += $" {DateTime.Now.DayOfWeek}";
			}
		}
		// Обработчик события CheckedChanged для checkBoxShowWeekday
		private void checkBoxShowWeekday_CheckedChanged(object sender, EventArgs e)
		{
			// Ничего не делаем, таймер обновит текст labelTime
		}
	}
}