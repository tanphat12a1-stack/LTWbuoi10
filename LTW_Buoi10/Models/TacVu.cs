using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LTW_Buoi10.Models
{
    public class CartItem
    {
        public int iMaSach { get; set; }
        public string iTenSach { get; set; }
        public string iAnhBia { get; set; }
        public double iDonGia { get; set; }
        public int iSoLuong { get; set; }
        public double ThanhTien
        {
            get { return iSoLuong * iDonGia;}
        }
        QLDHSDataContext data = new QLDHSDataContext("Data Source=MAINHATHUY\\SQLEXPRESS;Initial Catalog=QLDonHangSach;User ID=sa;Password=123");
        public CartItem(int MaSach)
        {
            tbl_SanPham sach = data.tbl_SanPhams.Single(n=>n.MaSanPham==MaSach);
            if (sach != null)
            {
                iMaSach = MaSach;
                iTenSach = sach.TenSP;
                iAnhBia = sach.HinhAnh;
                iDonGia = double.Parse(sach.DonGia.ToString());
                iSoLuong = 1;
            }
        }
    }
    public class GioHang
    {
        public List<CartItem> lst;
        public GioHang()
        {
            lst = new List<CartItem>();
        }
        public GioHang(List<CartItem> lstGH)
        {
            lst = lstGH;
        }
        //Tính số mặt hàng
        public int SoMatHang()
        {
            return lst.Count();
        }
        //Tính tổng số lượng mặt hàng
        public int TongSLHang()
        {
            return lst.Sum(n => n.iSoLuong);
        }
        //Tính tổng thành tiền
        public double TongThanhTien()
        {
            return lst.Sum(n => n.ThanhTien);
        }
        //Thêm sản phẩm
        public int Them(int iMaSach)
        {
            CartItem sanpham = lst.Find(n => n.iMaSach == iMaSach);
            if (sanpham == null)
            {
                CartItem sach = new CartItem(iMaSach);
                if (sach == null) return -1;
                lst.Add(sach);
            }
            else
            {
                sanpham.iSoLuong++;
            }
            return 1;
        }
    } 
}