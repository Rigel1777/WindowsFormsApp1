namespace WindowsFormsApp1
{
    partial class FrmProducto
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProducto));
            this.label1 = new System.Windows.Forms.Label();
            this.dgvProducto = new System.Windows.Forms.DataGridView();
            this.grBoxProducto = new System.Windows.Forms.GroupBox();
            this.chkEstado = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btmVolver = new System.Windows.Forms.Button();
            this.btmLimpiar = new System.Windows.Forms.Button();
            this.btmEliminar = new System.Windows.Forms.Button();
            this.btmEditar = new System.Windows.Forms.Button();
            this.btmAgregar = new System.Windows.Forms.Button();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lbNombre = new System.Windows.Forms.Label();
            this.lbCodigo = new System.Windows.Forms.Label();
            this.lbDescripcion = new System.Windows.Forms.Label();
            this.lbPrecio = new System.Windows.Forms.Label();
            this.lbStock = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducto)).BeginInit();
            this.grBoxProducto.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(288, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Control de productos";
            // 
            // dgvProducto
            // 
            this.dgvProducto.BackgroundColor = System.Drawing.Color.Chocolate;
            this.dgvProducto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducto.Location = new System.Drawing.Point(120, 37);
            this.dgvProducto.Name = "dgvProducto";
            this.dgvProducto.Size = new System.Drawing.Size(546, 139);
            this.dgvProducto.TabIndex = 1;
            this.dgvProducto.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellClick);
            this.dgvProducto.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductos_CellClick);
            this.dgvProducto.Click += new System.EventHandler(this.FrmProducto_Load);
            // 
            // grBoxProducto
            // 
            this.grBoxProducto.BackColor = System.Drawing.Color.White;
            this.grBoxProducto.Controls.Add(this.lbStock);
            this.grBoxProducto.Controls.Add(this.lbPrecio);
            this.grBoxProducto.Controls.Add(this.lbDescripcion);
            this.grBoxProducto.Controls.Add(this.lbCodigo);
            this.grBoxProducto.Controls.Add(this.lbNombre);
            this.grBoxProducto.Controls.Add(this.chkEstado);
            this.grBoxProducto.Controls.Add(this.label2);
            this.grBoxProducto.Controls.Add(this.btmVolver);
            this.grBoxProducto.Controls.Add(this.btmLimpiar);
            this.grBoxProducto.Controls.Add(this.btmEliminar);
            this.grBoxProducto.Controls.Add(this.btmEditar);
            this.grBoxProducto.Controls.Add(this.btmAgregar);
            this.grBoxProducto.Controls.Add(this.txtStock);
            this.grBoxProducto.Controls.Add(this.txtPrecio);
            this.grBoxProducto.Controls.Add(this.txtDescripcion);
            this.grBoxProducto.Controls.Add(this.txtNombre);
            this.grBoxProducto.Controls.Add(this.txtId);
            this.grBoxProducto.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grBoxProducto.Location = new System.Drawing.Point(50, 182);
            this.grBoxProducto.Name = "grBoxProducto";
            this.grBoxProducto.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.grBoxProducto.Size = new System.Drawing.Size(691, 256);
            this.grBoxProducto.TabIndex = 2;
            this.grBoxProducto.TabStop = false;
            this.grBoxProducto.Text = "Producto";
            // 
            // chkEstado
            // 
            this.chkEstado.AutoSize = true;
            this.chkEstado.Location = new System.Drawing.Point(129, 172);
            this.chkEstado.Name = "chkEstado";
            this.chkEstado.Size = new System.Drawing.Size(132, 25);
            this.chkEstado.TabIndex = 12;
            this.chkEstado.Text = "Activo/Inactivo";
            this.chkEstado.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 172);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(56, 21);
            this.label2.TabIndex = 11;
            this.label2.Text = "Estado";
            // 
            // btmVolver
            // 
            this.btmVolver.BackColor = System.Drawing.Color.SandyBrown;
            this.btmVolver.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btmVolver.Image = ((System.Drawing.Image)(resources.GetObject("btmVolver.Image")));
            this.btmVolver.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btmVolver.Location = new System.Drawing.Point(478, 204);
            this.btmVolver.Name = "btmVolver";
            this.btmVolver.Size = new System.Drawing.Size(180, 40);
            this.btmVolver.TabIndex = 3;
            this.btmVolver.Text = "Volver";
            this.btmVolver.UseVisualStyleBackColor = false;
            this.btmVolver.Click += new System.EventHandler(this.btmVolver_Click);
            // 
            // btmLimpiar
            // 
            this.btmLimpiar.BackColor = System.Drawing.Color.SandyBrown;
            this.btmLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btmLimpiar.Image = ((System.Drawing.Image)(resources.GetObject("btmLimpiar.Image")));
            this.btmLimpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btmLimpiar.Location = new System.Drawing.Point(478, 157);
            this.btmLimpiar.Name = "btmLimpiar";
            this.btmLimpiar.Size = new System.Drawing.Size(180, 40);
            this.btmLimpiar.TabIndex = 3;
            this.btmLimpiar.Text = "Limpiar campos";
            this.btmLimpiar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btmLimpiar.UseVisualStyleBackColor = false;
            this.btmLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // btmEliminar
            // 
            this.btmEliminar.BackColor = System.Drawing.Color.SandyBrown;
            this.btmEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btmEliminar.Image = ((System.Drawing.Image)(resources.GetObject("btmEliminar.Image")));
            this.btmEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btmEliminar.Location = new System.Drawing.Point(478, 109);
            this.btmEliminar.Name = "btmEliminar";
            this.btmEliminar.Size = new System.Drawing.Size(180, 40);
            this.btmEliminar.TabIndex = 3;
            this.btmEliminar.Text = "Eliminar producto";
            this.btmEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btmEliminar.UseVisualStyleBackColor = false;
            this.btmEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btmEditar
            // 
            this.btmEditar.BackColor = System.Drawing.Color.SandyBrown;
            this.btmEditar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btmEditar.Image = ((System.Drawing.Image)(resources.GetObject("btmEditar.Image")));
            this.btmEditar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btmEditar.Location = new System.Drawing.Point(478, 62);
            this.btmEditar.Name = "btmEditar";
            this.btmEditar.Size = new System.Drawing.Size(180, 40);
            this.btmEditar.TabIndex = 3;
            this.btmEditar.Text = "Modificar producto";
            this.btmEditar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btmEditar.UseVisualStyleBackColor = false;
            this.btmEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btmAgregar
            // 
            this.btmAgregar.BackColor = System.Drawing.Color.SandyBrown;
            this.btmAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btmAgregar.Image = ((System.Drawing.Image)(resources.GetObject("btmAgregar.Image")));
            this.btmAgregar.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btmAgregar.Location = new System.Drawing.Point(478, 15);
            this.btmAgregar.Name = "btmAgregar";
            this.btmAgregar.Size = new System.Drawing.Size(180, 40);
            this.btmAgregar.TabIndex = 10;
            this.btmAgregar.Text = "Agregar producto";
            this.btmAgregar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btmAgregar.UseVisualStyleBackColor = false;
            this.btmAgregar.Click += new System.EventHandler(this.btnNuevo_Click);
            // 
            // txtStock
            // 
            this.txtStock.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtStock.Location = new System.Drawing.Point(342, 119);
            this.txtStock.Name = "txtStock";
            this.txtStock.Size = new System.Drawing.Size(100, 29);
            this.txtStock.TabIndex = 9;
            // 
            // txtPrecio
            // 
            this.txtPrecio.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtPrecio.Location = new System.Drawing.Point(129, 119);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(100, 29);
            this.txtPrecio.TabIndex = 7;
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtDescripcion.Location = new System.Drawing.Point(129, 72);
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(313, 29);
            this.txtDescripcion.TabIndex = 5;
            // 
            // txtNombre
            // 
            this.txtNombre.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtNombre.Location = new System.Drawing.Point(342, 29);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 29);
            this.txtNombre.TabIndex = 3;
            // 
            // txtId
            // 
            this.txtId.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtId.Location = new System.Drawing.Point(129, 26);
            this.txtId.Name = "txtId";
            this.txtId.Size = new System.Drawing.Size(100, 29);
            this.txtId.TabIndex = 0;
            // 
            // lbNombre
            // 
            this.lbNombre.AutoSize = true;
            this.lbNombre.Location = new System.Drawing.Point(255, 29);
            this.lbNombre.Name = "lbNombre";
            this.lbNombre.Size = new System.Drawing.Size(71, 21);
            this.lbNombre.TabIndex = 13;
            this.lbNombre.Text = "Nombre:";
            // 
            // lbCodigo
            // 
            this.lbCodigo.AutoSize = true;
            this.lbCodigo.BackColor = System.Drawing.Color.White;
            this.lbCodigo.Location = new System.Drawing.Point(27, 29);
            this.lbCodigo.Name = "lbCodigo";
            this.lbCodigo.Size = new System.Drawing.Size(63, 21);
            this.lbCodigo.TabIndex = 14;
            this.lbCodigo.Text = "Código:";
            // 
            // lbDescripcion
            // 
            this.lbDescripcion.AutoSize = true;
            this.lbDescripcion.Location = new System.Drawing.Point(27, 70);
            this.lbDescripcion.Name = "lbDescripcion";
            this.lbDescripcion.Size = new System.Drawing.Size(94, 21);
            this.lbDescripcion.TabIndex = 15;
            this.lbDescripcion.Text = "Descripción:";
            // 
            // lbPrecio
            // 
            this.lbPrecio.AutoSize = true;
            this.lbPrecio.Location = new System.Drawing.Point(27, 120);
            this.lbPrecio.Name = "lbPrecio";
            this.lbPrecio.Size = new System.Drawing.Size(56, 21);
            this.lbPrecio.TabIndex = 16;
            this.lbPrecio.Text = "Precio:";
            // 
            // lbStock
            // 
            this.lbStock.AutoSize = true;
            this.lbStock.Location = new System.Drawing.Point(276, 120);
            this.lbStock.Name = "lbStock";
            this.lbStock.Size = new System.Drawing.Size(50, 21);
            this.lbStock.TabIndex = 17;
            this.lbStock.Text = "Stock:";
            // 
            // FrmProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SaddleBrown;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.grBoxProducto);
            this.Controls.Add(this.dgvProducto);
            this.Controls.Add(this.label1);
            this.Name = "FrmProducto";
            this.Text = "FrmProducto";
            this.Load += new System.EventHandler(this.FrmProducto_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducto)).EndInit();
            this.grBoxProducto.ResumeLayout(false);
            this.grBoxProducto.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvProducto;
        private System.Windows.Forms.GroupBox grBoxProducto;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Button btmAgregar;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Button btmVolver;
        private System.Windows.Forms.Button btmLimpiar;
        private System.Windows.Forms.Button btmEliminar;
        private System.Windows.Forms.Button btmEditar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkEstado;
        private System.Windows.Forms.Label lbNombre;
        private System.Windows.Forms.Label lbCodigo;
        private System.Windows.Forms.Label lbStock;
        private System.Windows.Forms.Label lbPrecio;
        private System.Windows.Forms.Label lbDescripcion;
    }
}