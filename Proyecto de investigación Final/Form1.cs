using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Proyecto_de_investigación_Final
{
    public partial class Form1 : Form
    {
        List<long> numeros = new List<long>();

        public Form1()
        {
            InitializeComponent();
        }

        // Generar números
        private void btnGenerarNumeros_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbRegistros.Text))
            {
                MessageBox.Show("Ingrese la cantidad de registros.");
                return;
            }

            if (!long.TryParse(tbRegistros.Text, out long cant))
            {
                MessageBox.Show("Ingrese un número válido.");
                return;
            }

            numeros.Clear();
            Random rdn = new Random();

            progressBar1.Maximum = (int)Math.Min(cant, int.MaxValue);
            progressBar1.Value = 0;

            Stopwatch sw = new Stopwatch();
            lblInicio.Text = "Tiempo de Inicio: " + DateTime.Now.ToString("HH:mm:ss");
            sw.Start();

            for (long i = 0; i < cant; i++)
            {
                numeros.Add(rdn.Next(100, 500000));
                if (i % 1000 == 0 && i < int.MaxValue)
                    progressBar1.Value = (int)i;
                Application.DoEvents();
            }

            progressBar1.Value = progressBar1.Maximum;

            lstDatos.DataSource = null;
            lstDatos.DataSource = numeros;

            sw.Stop();
            lblFin.Text = "Tiempo de Fin: " + DateTime.Now.ToString("HH:mm:ss");
            lblDuracion.Text = "Duración: " + sw.ElapsedMilliseconds / 1000.0 + " segundos";
        }

        // Botón Ordenar (Selection Sort)
        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            if (numeros.Count == 0)
            {
                MessageBox.Show("Primero genere los datos.");
                return;
            }

            List<long> temp = new List<long>(numeros);

            Stopwatch sw = new Stopwatch();
            lblInicio.Text = "Tiempo de Inicio: " + DateTime.Now.ToString("HH:mm:ss");
            sw.Start();

            for (int i = 0; i < temp.Count - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < temp.Count; j++)
                    if (temp[j] < temp[minIndex])
                        minIndex = j;

                long t = temp[minIndex];
                temp[minIndex] = temp[i];
                temp[i] = t;
            }

            sw.Stop();

            lstOrdenado.DataSource = null;
            lstOrdenado.DataSource = temp;

            lblFin.Text = "Tiempo de Fin: " + DateTime.Now.ToString("HH:mm:ss");
            lblDuracion.Text = "Duración: " + sw.ElapsedMilliseconds / 1000.0 + " segundos";
        }

        // Selection Sort (botón independiente)
        private void btnSelectionSort_Click(object sender, EventArgs e)
        {
            btnOrdenar_Click(sender, e); // Reutiliza el botón Ordenar
        }

        // Merge Sort
        private void btnMergeSort_Click(object sender, EventArgs e)
        {
            if (numeros.Count == 0)
            {
                MessageBox.Show("Primero genere los datos.");
                return;
            }

            Stopwatch sw = new Stopwatch();
            lblInicio.Text = "Tiempo de Inicio: " + DateTime.Now.ToString("HH:mm:ss");
            sw.Start();

            List<long> sorted = MergeSort(numeros);

            sw.Stop();

            lstOrdenado.DataSource = null;
            lstOrdenado.DataSource = sorted;

            lblFin.Text = "Tiempo de Fin: " + DateTime.Now.ToString("HH:mm:ss");
            lblDuracion.Text = "Duración: " + sw.ElapsedMilliseconds / 1000.0 + " segundos";
        }

        private List<long> MergeSort(List<long> list)
        {
            if (list.Count <= 1) return list;
            int mid = list.Count / 2;
            var left = MergeSort(list.GetRange(0, mid));
            var right = MergeSort(list.GetRange(mid, list.Count - mid));
            return Merge(left, right);
        }

        private List<long> Merge(List<long> left, List<long> right)
        {
            List<long> result = new List<long>();
            int i = 0, j = 0;
            while (i < left.Count && j < right.Count)
            {
                if (left[i] <= right[j])
                    result.Add(left[i++]);
                else
                    result.Add(right[j++]);
            }
            result.AddRange(left.GetRange(i, left.Count - i));
            result.AddRange(right.GetRange(j, right.Count - j));
            return result;
        }

        // Jump Search
        private void btnJumpSearch_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(tbBuscar.Text, out long key))
            {
                MessageBox.Show("Ingrese un número válido para buscar.");
                return;
            }

            List<long> sorted = MergeSort(numeros);
            int index = JumpSearch(sorted, key);
            lblResultado.Text = index >= 0 ? $"Encontrado en índice {index}" : "No encontrado";
        }

        private int JumpSearch(List<long> list, long key)
        {
            int n = list.Count;
            int step = (int)Math.Sqrt(n);
            int prev = 0;
            while (prev < n && list[Math.Min(step, n) - 1] < key)
            {
                prev = step;
                step += (int)Math.Sqrt(n);
                if (prev >= n) return -1;
            }
            for (int i = prev; i < Math.Min(step, n); i++)
                if (list[i] == key) return i;
            return -1;
        }

        // Interpolation Search
        private void btnInterpolationSearch_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(tbBuscar.Text, out long key))
            {
                MessageBox.Show("Ingrese un número válido para buscar.");
                return;
            }

            List<long> sorted = MergeSort(numeros);
            int index = InterpolationSearch(sorted, key);
            lblResultado.Text = index >= 0 ? $"Encontrado en índice {index}" : "No encontrado";
        }

        private int InterpolationSearch(List<long> list, long key)
        {
            int low = 0, high = list.Count - 1;
            while (low <= high && key >= list[low] && key <= list[high])
            {
                if (low == high)
                    return list[low] == key ? low : -1;

                int pos = low + (int)((double)(high - low) / (list[high] - list[low]) * (key - list[low]));

                if (list[pos] == key) return pos;
                if (list[pos] < key) low = pos + 1;
                else high = pos - 1;
            }
            return -1;
        }
    }
}