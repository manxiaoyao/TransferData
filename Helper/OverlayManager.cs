using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Drawing;
using System.Windows.Forms;

public class QueryOverlayManager : IDisposable
{
    private readonly Form _parentForm;
    private readonly Panel _maskLayer;
    private readonly PictureBox _animation;
    private readonly Label _messageLabel;
    private bool _isDisposed;

    public QueryOverlayManager(Form parentForm)
    {
        _parentForm = parentForm;

        // 1. 遮罩层（固定尺寸或自适应）
        _maskLayer = new Panel
        {
            Size = new Size(200, 200), // 明确尺寸
            BackColor = Color.FromArgb(200, Color.DarkGray),
            Padding = new Padding(15)
        };

        // 2. 动画控件（强制透明背景）
        _animation = new PictureBox
        {
            BackColor = Color.Transparent,
            Image = TransferData.Properties.Resources.LoadingAnimation ?? throw new Exception("动画资源缺失"),
            SizeMode = PictureBoxSizeMode.CenterImage,
            Dock = DockStyle.Top,
            Height = 200,
            Width = 200,
        };


        // 4. 布局容器（确保透明传递）
        var container = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(5)
        };
        container.Controls.AddRange(new Control[] { _animation });
        _maskLayer.Controls.Add(container);
        parentForm.Controls.Add(_maskLayer);
    }

    public void ShowMask()
    {
        if (_isDisposed) return;

        // 必须在UI线程执行
        if (_parentForm.InvokeRequired)
        {
            _parentForm.Invoke(new Action(ShowMask));
            return;
        }

        // 1. 动态计算位置（强制居中）
        _maskLayer.Location = new Point(
            (_parentForm.ClientSize.Width - _maskLayer.Width) / 2,
            (_parentForm.ClientSize.Height - _maskLayer.Height) / 2);

        // 2. 提升到最上层
        _maskLayer.BringToFront();
        _maskLayer.Visible = true;

        // 3. 强制刷新（解决延迟显示）
        _maskLayer.Refresh();
    }


    public void Dispose()
    {
        if (_isDisposed) return;
        _maskLayer?.Dispose();
        _animation?.Dispose();
        _messageLabel?.Dispose();
        _isDisposed = true;
    }
}
