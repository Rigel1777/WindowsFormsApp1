namespace WindowsFormsApp1.CapaPresentacion
{
    partial class FrmPruebas
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnProbarStock = new System.Windows.Forms.Button();
            this.btnProbarClientes = new System.Windows.Forms.Button();
            this.btnProbarPagos = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnValidarVenta = new System.Windows.Forms.Button();
            this.btnProbarVentaTransaccional = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnProbarStock
            // 
            this.btnProbarStock.Location = new System.Drawing.Point(114, 135);
            this.btnProbarStock.Name = "btnProbarStock";
            this.btnProbarStock.Size = new System.Drawing.Size(135, 54);
            this.btnProbarStock.TabIndex = 0;
            this.btnProbarStock.Text = "Stock";
            this.btnProbarStock.UseVisualStyleBackColor = true;
            this.btnProbarStock.Click += new System.EventHandler(this.btnProbarStock_Click);
            // 
            // btnProbarClientes
            // 
            this.btnProbarClientes.Location = new System.Drawing.Point(275, 135);
            this.btnProbarClientes.Name = "btnProbarClientes";
            this.btnProbarClientes.Size = new System.Drawing.Size(135, 54);
            this.btnProbarClientes.TabIndex = 1;
            this.btnProbarClientes.Text = "Clientes Archivos";
            this.btnProbarClientes.UseVisualStyleBackColor = true;
            this.btnProbarClientes.Click += new System.EventHandler(this.btnProbarClientes_Click);
            // 
            // btnProbarPagos
            // 
            this.btnProbarPagos.Location = new System.Drawing.Point(427, 135);
            this.btnProbarPagos.Name = "btnProbarPagos";
            this.btnProbarPagos.Size = new System.Drawing.Size(135, 54);
            this.btnProbarPagos.TabIndex = 2;
            this.btnProbarPagos.Text = "Probar Pagos";
            this.btnProbarPagos.UseVisualStyleBackColor = true;
            this.btnProbarPagos.Click += new System.EventHandler(this.btnProbarPagos_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(581, 135);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(135, 54);
            this.btnCerrar.TabIndex = 3;
            this.btnCerrar.Text = "cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // btnValidarVenta
            // 
            this.btnValidarVenta.Location = new System.Drawing.Point(427, 215);
            this.btnValidarVenta.Name = "btnValidarVenta";
            this.btnValidarVenta.Size = new System.Drawing.Size(135, 54);
            this.btnValidarVenta.TabIndex = 4;
            this.btnValidarVenta.Text = "Validar Venta";
            this.btnValidarVenta.UseVisualStyleBackColor = true;
            this.btnValidarVenta.Click += new System.EventHandler(this.btnValidarVenta_Click);
            // 
            // btnProbarVentaTransaccional
            // 
            this.btnProbarVentaTransaccional.Location = new System.Drawing.Point(275, 215);
            this.btnProbarVentaTransaccional.Name = "btnProbarVentaTransaccional";
            this.btnProbarVentaTransaccional.Size = new System.Drawing.Size(135, 54);
            this.btnProbarVentaTransaccional.TabIndex = 5;
            this.btnProbarVentaTransaccional.Text = "Prueba de Venta Rapida";
            this.btnProbarVentaTransaccional.UseVisualStyleBackColor = true;
            this.btnProbarVentaTransaccional.Click += new System.EventHandler(this.btnProbarVentaTransaccional_Click);
            // 
            // FrmPruebas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(845, 513);
            this.Controls.Add(this.btnProbarVentaTransaccional);
            this.Controls.Add(this.btnValidarVenta);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnProbarPagos);
            this.Controls.Add(this.btnProbarClientes);
            this.Controls.Add(this.btnProbarStock);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmPruebas";
            this.Text = "FrmPruebas";
            this.Load += new System.EventHandler(this.FrmPruebas_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnProbarStock;
        private System.Windows.Forms.Button btnProbarClientes;
        private System.Windows.Forms.Button btnProbarPagos;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnValidarVenta;
        private System.Windows.Forms.Button btnProbarVentaTransaccional;
    }
}