using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using haiqin3.Models;

namespace haiqin3.Controllers
{
    public class SVController : ApiController
    {
        QLSVEntities db = new QLSVEntities();
        [HttpGet]
        [Route("api/getall")]
        public IEnumerable<SV> getall()
        {
            return db.SVs;
        }
        [HttpGet]
        [Route("api/getbyclass/{class_name}")]
        public IEnumerable<SV> getbyclass(string class_name)
        {
            return db.SVs.Where(x => x.Lop == class_name);

        }
        [HttpPost]
        [Route("api/post")]
        public IHttpActionResult post(SV sv)
        {
            try
            {
                if (sv.DiemTB < 0 || sv.DiemTB > 10)
                {
                    return Ok("Diem khong hop le / ");
                }
                var svfind = db.SVs.FirstOrDefault(x => x.MaSV == sv.MaSV);
                if (svfind == null)
                {
                    db.SVs.Add(sv);
                    db.SaveChanges();
                    return Ok("them thanh cong");
                }
                return Ok("da co sinh vien ma nay/ them that bai");
            }
            catch (Exception ex) {
                return BadRequest($"co loi xay ra : {ex.Message}");
            } }
        [HttpPut]
        [Route("api/put")]
        public IHttpActionResult put(SV sv)
        { 
    try
        {
            if (sv.DiemTB < 0 || sv.DiemTB > 10)
            {
                return Ok("Diem khong hop le/ cap nhat that bai ");
            }
            var svfind = db.SVs.FirstOrDefault(x => x.MaSV == sv.MaSV);
            if (svfind != null)
            {
                svfind.Hoten = sv.Hoten;
                svfind.Lop = sv.Lop;
                svfind.DiemTB = sv.DiemTB;
                db.SaveChanges();
                return Ok("cap nhat thanh cong");
            }
            return Ok("ko co sinh vien ma nay/ them that bai");
        }
            catch (Exception ex) {
                return BadRequest($"co loi xay ra : {ex.Message}");
  } }
        [HttpDelete]
        [Route("api/delete/{id}")]
        public IHttpActionResult delete( string id) 
           

        {
            var svfind = db.SVs.FirstOrDefault(x => x.MaSV == id);
            if (svfind != null)
            {
                db.SVs.Remove(svfind);
                db.SaveChanges();
                return Ok("xoa thanh cong");
            }
            return Ok("ko co sinh vien ma nay/ xoa that bai");
        }
            
        }

    }
    
    

