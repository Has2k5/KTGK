using KTGK.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KTGK
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Load += Form1_Load;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string id = textBox1.Text.Trim();

           
            if (id.Length != 9 && id.Length != 12)
            {
                MessageBox.Show("Vui lòng nhập CCCD (12 số) hoặc CMND (9 số).", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

           
            if (!id.All(char.IsDigit))
            {
                MessageBox.Show("CCCD/CMND chỉ được chứa các chữ số.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.SelectAll();
                textBox1.Focus();
                return;
            }

            try
            {
                using (var db = new Mycon())
                {
                    var nv = db.NHANVIENs.FirstOrDefault(n => n.ID == id);

                    
                    groupBox2.Enabled = true;

                    if (nv == null)
                    {
                        
                        MessageBox.Show("Không tìm thấy nhân viên với CCCD/CMND này.\n" +
                                        "Bạn có thể nhập thông tin mới và nhấn \"Cập nhật\" để thêm.",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                      
                        textBox2.Clear();
                        textBox3.Text = "1";                    
                        checkBox1.Checked = true;                
                        checkBox2.Checked = false;

                      
                        if (comboBox1.Items.Count > 0 && comboBox1.SelectedIndex < 0)
                            comboBox1.SelectedIndex = 0;

                        textBox2.Focus();
                    }
                    else
                    {
                       
                        textBox2.Text = nv.HoTen ?? string.Empty;
                        textBox3.Text = nv.SoLanXN.ToString();
                        checkBox1.Checked = nv.AmTinh;
                        checkBox2.Checked = !nv.AmTinh;

                       
                        if (nv.MaCty != null)
                        {
                            comboBox1.SelectedValue = nv.MaCty;
                        }
                        else if (comboBox1.Items.Count > 0)
                        {
                            comboBox1.SelectedIndex = 0;
                        }

                        textBox2.Focus(); 
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tra cứu dữ liệu:\n{ex.Message}", "Lỗi hệ thống",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
               
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string id = textBox1.Text.Trim();

            
            try
            {
                using (var db = new Mycon())
                {
                    var nv = db.NHANVIENs.FirstOrDefault(n => n.ID == id);
                    bool isNew = nv == null;

                    if (isNew)
                    {
                        nv = new NHANVIEN
                        {
                            ID = id,
                            HoTen = textBox2.Text.Trim(),
                            SoLanXN = ParseIntOrDefault(textBox3.Text.Trim(), 1),
                            AmTinh = checkBox1.Checked,
                            MaCty = GetSelectedCompanyCode()
                        };

                        db.NHANVIENs.Add(nv);
                        db.SaveChanges();

                        MessageBox.Show("Thêm mới thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        
                        nv.HoTen = textBox2.Text.Trim();
                        nv.SoLanXN = ParseIntOrDefault(textBox3.Text.Trim(), nv.SoLanXN);
                        nv.AmTinh = checkBox1.Checked;
                        nv.MaCty = GetSelectedCompanyCode();

                        db.Entry(nv).State = System.Data.Entity.EntityState.Modified;
                        db.SaveChanges();

                        MessageBox.Show("Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }

                
                LoadDataGrid();

                
                ResetFormToDefaults();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void LoadCompanies()
        {
            try
            {
                using (var db = new Mycon())
                {
                    var companies = db.CONGTies.ToList();
                    comboBox1.DisplayMember = "TenCty";
                    comboBox1.ValueMember = "MaCty";
                    comboBox1.DataSource = companies;
                }
            }
            catch
            {
               
                comboBox1.DataSource = null;
            }
        }

        private void LoadDataGrid()
        {
            try
            {
                using (var db = new Mycon())
                {
                    var list = db.NHANVIENs
                        .Select(n => new
                        {
                            ID = n.ID,
                            HoTen = n.HoTen,
                            SoLanXN = n.SoLanXN,
                            KQ = n.AmTinh ? "Âm Tính" : "Dương Tính",
                            TenCty = n.CONGTY != null ? n.CONGTY.TenCty : n.MaCty
                        })
                        .ToList();

                    dataGridView1.DataSource = list;
                }
            }
            catch
            {
                dataGridView1.DataSource = null;
            }
        }


        private void ResetFormToDefaults()
        {
            groupBox2.Enabled = false;
            textBox2.Clear();
            textBox3.Clear();
            checkBox1.Checked = false;
            checkBox2.Checked = false;

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        private int ParseIntOrDefault(string s, int defaultValue)
        {
            int v;
            if (int.TryParse(s, out v))
                return v;
            return defaultValue;
        }

        private string GetSelectedCompanyCode()
        {
            if (comboBox1.SelectedItem is CONGTY c)
                return c.MaCty;
            if (comboBox1.SelectedValue is string val)
                return val;
            return null;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadCompanies();
            LoadDataGrid();
            ResetFormToDefaults();
        }

        private void danhSáchNVDươngTínhF1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new Mycon())
                {
      
                    var positiveList = db.NHANVIENs
                        .Where(n => !n.AmTinh)
                        .Select(n => new
                        {
                            ID = n.ID,
                            HoTen = n.HoTen,
                            SoLanXN = n.SoLanXN,
                            KQ = "Dương Tính",
                            TenCty = n.CONGTY != null ? n.CONGTY.TenCty : n.MaCty
                        })
                        .ToList();

                    dataGridView1.DataSource = positiveList;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy danh sách dương tính: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
