using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW_Buoi10.Models;
namespace LTW_Buoi10.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        QLDHSDataContext data = new QLDHSDataContext("Data Source=MAINHATHUY\\SQLEXPRESS;Initial Catalog=QLDonHangSach;User ID=sa;Password=123");
        public ActionResult Index()
        {
            List<tbl_SanPham> dsSP = data.tbl_SanPhams.ToList();
            return View(dsSP);
        }
        public ActionResult DangNhap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DangNhap(FormCollection fc)
        {
            tbl_KhachHang dsKH = data.tbl_KhachHangs.FirstOrDefault(k => k.TenKH == fc["txtname"] && k.MatKhau == fc["txtPass"]);
            if (dsKH != null)
            {
                Session["kh"] = dsKH;
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        public ActionResult DangXuat()
        {
            Session["kh"] = null;
            return RedirectToAction("Index");
        }
        public ActionResult ThemMatHang(int msp)
        {
            GioHang gh = (GioHang)Session["gh"];
            if (gh == null) gh = new GioHang();
            int kq = gh.Them(msp);
            if (kq == 1)
            {
                Session["gh"] = gh;
                return RedirectToAction("Index", "Home");
            }
            return View();
        }
        public ActionResult XemGioHang()
        {
            GioHang gh = (GioHang)Session["gh"];
            return View(gh);
        }
        [HttpPost]
        public ActionResult LuuDonHang(string txtNgayHenGiao)
        {
            tbl_KhachHang khach = Session["kh"] as tbl_KhachHang;
            if(khach == null)
            {
                return RedirectToAction("Index", "Home");
            }
            else
            {
                GioHang gio = Session["gh"] as GioHang;
                if(gio == null || gio.TongSLHang() == 0)
                {
                    return RedirectToAction("XemGioHang", "Home");
                }
                else
                {
                    tbl_HoaDon hd = new tbl_HoaDon();
                    hd.NgayHoaDon = DateTime.Now;
                    hd.MaKH = khach.MaKhachHang;
                    hd.NgayGiao = DateTime.Parse(txtNgayHenGiao);

                    data.tbl_HoaDons.InsertOnSubmit(hd);
                    data.SubmitChanges();

                    foreach(CartItem sp in gio.lst)
                    {
                        tbl_ChiTiet ct = new tbl_ChiTiet();
                        ct.MaHD = hd.MaHoaDon;
                        ct.MaSP = sp.iMaSach;
                        ct.SoLuong = sp.iSoLuong;
                        data.tbl_ChiTiets.InsertOnSubmit(ct);
                        data.SubmitChanges();
                    }
                    Session["gh"] = null;
                }
            }
            return RedirectToAction("Index", "Home");
        }
        
    }
}
