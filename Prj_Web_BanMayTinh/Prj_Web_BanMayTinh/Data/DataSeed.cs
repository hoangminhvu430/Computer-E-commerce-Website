using Microsoft.AspNetCore.Identity;
using Prj_Web_BanMayTinh.ChucNangPhanQuyen;

namespace Prj_Web_BanMayTinh.Data
{
    public class DataSeed
    {
        public static async Task KhoiTaoDuLieuMacDinh(IServiceProvider dichVu)
        {
            var quanLyNguoiDung = dichVu.GetService<UserManager<IdentityUser>>();
            var quanLyVaiTro = dichVu.GetService<RoleManager<IdentityRole>>();

            //Them 1 vai tro vao co so du lieu
            await quanLyVaiTro.CreateAsync(new IdentityRole(PhanQuyen.Admin.ToString()));
            await quanLyVaiTro.CreateAsync(new IdentityRole(PhanQuyen.User.ToString()));

            //Tao thong tin mac dinh cho Admin
            //Username,email,xac thuc email
            var quanTri = new IdentityUser
            {
                UserName = "testadmin@gmail.com",
                Email = "testadmin@gmail.com",
                EmailConfirmed = true
            };

            var nguoiDungTrongCSDL = await quanLyNguoiDung.FindByEmailAsync(quanTri.Email);
            //Neu tai khoan chua co trong csdl
            if(nguoiDungTrongCSDL is null)
            {
                //Tao tk admin voi matkhau
                await quanLyNguoiDung.CreateAsync(quanTri, "Vu@123");
                await quanLyNguoiDung.AddToRoleAsync(quanTri, PhanQuyen.Admin.ToString());
            }
        }
    }
}
