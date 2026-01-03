using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.Script.Services;
using Syncfusion.Pdf;
using Syncfusion.Pdf.Graphics;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Drawing;

namespace BA_new_mobility_function
{
    /// <summary>
    /// Summary description for BAnewfunction
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class BAnewfunction : System.Web.Services.WebService
    {

        JavaScriptSerializer js = new JavaScriptSerializer();
        localhost.RecoveryDB db = new localhost.RecoveryDB();
        localhostnew.ESSDBAccess ib = new localhostnew.ESSDBAccess();
        DataTable dt, dt1 = new DataTable();

        public class RValue
        {

            public string status { get; set; }
            public string result { get; set; }
        }

        public class ResultModel
        {
            public string status { get; set; }
            public string result { get; set; }
        }

        public class bacall_data
        {
            public string refer_name { get; set; }

            public string phone1 { get; set; }
            public string phone2 { get; set; }
            public string Branch_id { get; set; }
            public string Branch_name { get; set; }
            public string numberof_call { get; set; }
            public string last_response { get; set; }
            public string last_remark { get; set; }
        }

        public class bacall_data_list
        {
            public List<bacall_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_shopBoard_data
        {
            public string shop_name { get; set; }

            public string phone1 { get; set; }

            public string Branch_name { get; set; }

            public string branch_id { get; set; }

            public string numberof_call { get; set; }
            public string last_response { get; set; }
            public string last_remark { get; set; }
        }

        public class ba_shopBoard_data_list
        {
            public List<ba_shopBoard_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_agreementExp_data
        {
            public string BA_name { get; set; }

            public string phone1 { get; set; }

            public string BA_code { get; set; }

            public string expr_date { get; set; }

            public string branchid { get; set; }
            public string BRANCH_NAME { get; set; }

            public string numberof_call { get; set; }

            public string last_remark { get; set; }
            public string last_respose { get; set; }
        }

        public class ba_agreementExp_data_list
        {
            public List<ba_agreementExp_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_personalVst_data
        {
            public string Cust_name { get; set; }

            public string phone_no { get; set; }

            public string BRANCH_ID { get; set; }

            public string BRANCH_NAME { get; set; }

            public string numberof_call { get; set; }

            public string last_remark { get; set; }
            public string last_respose { get; set; }
        }

        public class ba_personalVst_data_list
        {
            public List<ba_personalVst_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_Ashirvad_data
        {
            public string center_head { get; set; }

            public string mobile { get; set; }

            public string ch_clientid { get; set; }

            public string BRANCH_NAME { get; set; }

            public string numberof_call { get; set; }

            public string last_remark { get; set; }
            public string last_respose { get; set; }
        }

        public class ba_Ashirvad_data_list
        {
            public List<ba_Ashirvad_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_lead_data
        {
            public string refe_name { get; set; }

            public string ref_phn1 { get; set; }

            public string ref_phn2 { get; set; }


            public string BRANCH_id { get; set; }

            public string BRANCH_NAME { get; set; }

            public string BA_code { get; set; }

            public string numberof_call { get; set; }

            public string last_remark { get; set; }
            public string last_respose { get; set; }
        }

        public class ba_lead_data_list
        {
            public List<ba_lead_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_inacive_data
        {
            public string BAcode { get; set; }

            public string BA_name { get; set; }

            public string phone1 { get; set; }



            public string numberof_call { get; set; }

            public string last_remark { get; set; }
            public string last_respose { get; set; }
        }

        public class ba_inacive_data_list
        {
            public List<ba_inacive_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_code_data
        {
            public string ba_code { get; set; }
            public string Ba_codeData { get; set; }
        }

        public class ba_code_data_list
        {
            public List<ba_code_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_code_approve_data
        {
            public string B_state_id { get; set; }
            public string B_dist_id { get; set; }
            public string bank_id { get; set; }
            public string Bank_branchName { get; set; }
            public string ifsc_code { get; set; }
            public string acc_type { get; set; }
            public string Account_name { get; set; }
            public string cust_name { get; set; }
            public string B_state_name { get; set; }
            public string B_district_name { get; set; }
            public string bankname { get; set; }
            public string beneficiary_account { get; set; }
            public string mobile_number { get; set; }
            public string ba_name { get; set; }
            public string address { get; set; }
            public string pin_code { get; set; }
            public string gender { get; set; }
            public string age { get; set; }
            public string Cp_state_id { get; set; }
            public string Cp_district_id { get; set; }
            public string p_qfn_id { get; set; }
            public string occuptn_id { get; set; }
            public string DOB { get; set; }
            public string C_state_name { get; set; }
            public string C_district_name { get; set; }
            public string post_office { get; set; }
            public string pan_no { get; set; }

            public string branchname { get; set; }




            public string status { get; set; }
            public string result { get; set; }
        }

        public class Doc_status
        {

            public string status { get; set; }
            public string result { get; set; }

            public string filename { get; set; }

        }

        public class ba_bitthday_data
        {
            public string BA_name { get; set; }

            public string bacode { get; set; }

            public string phone1 { get; set; }

            public string dob { get; set; }

            public string branch_name { get; set; }
            public string branch_id { get; set; }
        }

        public class ba_bitthday_data_list
        {
            public List<ba_bitthday_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class ba_wedding_data
        {
            public string BA_name { get; set; }

            public string bacode { get; set; }

            public string phone1 { get; set; }

            public string dob { get; set; }

            public string branch_name { get; set; }
            public string branch_id { get; set; }
        }

        public class ba_wedding_data_list
        {
            public List<ba_wedding_data> dtlllist { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class moratorium_cust_data
        {
            public string cust_id_value { get; set; }

            public string cust_idname { get; set; }
        }

        public class moratorium_cust_data_list
        {

            public List<moratorium_cust_data> dtlllist { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        public class moratorium_plegdata
        {
            public string plenum_value { get; set; }

            public string pleg_numname { get; set; }
        }

        public class moratorium_plegdata_list
        {

            public List<moratorium_plegdata> dtlllist { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        public class moratorium_autodata
        {
            public string cust_name { get; set; }

            public string phone_no { get; set; }

            public string address { get; set; }

            public string required_amount { get; set; }

            public string status { get; set; }

            public string result { get; set; }
        }

        public class morotorium_report_data
        {
            public string division_id { get; set; }

            public string division_name { get; set; }

            public string Tot_moritum_avaid_cust { get; set; }

            public string called { get; set; }

            public string not_called { get; set; }
            public string Today_reduction { get; set; }
            public string MTD_reduction { get; set; }

            public string Pending { get; set; }


        }

        public class morotorium_report_data_list
        {
            public List<morotorium_report_data> dtlllist { get; set; }
            public string status { get; set; }

            public string result { get; set; }

        }
        [WebMethod]
        public string isSessionValid(string sessionId)
        {
            DataSet dS = new DataSet();
            DataTable dt = new DataTable();
            ResultModel ResultData = new ResultModel();
            String result = "";

            try
            {
                dS = ib.callToProcMobAppESS(4, sessionId);
                dt = dS.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow dr in dt.Rows)
                    {
                        result = dr["status"].ToString();
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }

            return result;
        }

        [WebMethod]
        public void BA_Refer_Call(string empcode, string postBased, string division_id, string sessionId)
        {
            RValue stateNotes = new RValue();
            bacall_data_list val = new bacall_data_list();
            List<bacall_data> vallist = new List<bacall_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = empcode + "~" + postBased + "~" + division_id;
                    dt = db.get_ba_new_method("4", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new bacall_data()
                            {
                                refer_name = dr[0].ToString(),
                                phone1 = dr[1].ToString(),
                                phone2 = dr[2].ToString(),
                                Branch_id = dr[3].ToString(),
                                Branch_name = dr[4].ToString(),
                                numberof_call = dr[5].ToString(),
                                last_remark = dr[6].ToString(),
                                last_response = dr[7].ToString()

                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void BA_Shop_board_call(string empcode, string postBased, string division_id, string sessionId)
        {
            RValue stateNotes = new RValue();
            ba_shopBoard_data_list val = new ba_shopBoard_data_list();
            List<ba_shopBoard_data> vallist = new List<ba_shopBoard_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = empcode + "~" + postBased + "~" + division_id;
                    dt = db.get_ba_new_method("5", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new ba_shopBoard_data()
                            {
                                shop_name = dr[0].ToString(),
                                phone1 = dr[1].ToString(),
                                Branch_name = dr[2].ToString(),
                                branch_id = dr[3].ToString(),
                                numberof_call = dr[4].ToString(),
                                last_remark = dr[5].ToString(),
                                last_response = dr[6].ToString(),


                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void BA_AgreementExp_call(string empcode, string postBased, string division_id, string sessionId)
        {
            RValue stateNotes = new RValue();
            ba_agreementExp_data_list val = new ba_agreementExp_data_list();
            List<ba_agreementExp_data> vallist = new List<ba_agreementExp_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = empcode + "~" + postBased + "~" + division_id;
                    dt = db.get_ba_new_method("6", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new ba_agreementExp_data()
                            {
                                BA_name = dr[0].ToString(),
                                phone1 = dr[1].ToString(),
                                BA_code = dr[2].ToString(),
                                expr_date = dr[3].ToString(),
                                branchid = dr[4].ToString(),
                                BRANCH_NAME = dr[5].ToString(),
                                numberof_call = dr[6].ToString(),
                                last_remark = dr[7].ToString(),
                                last_respose = dr[8].ToString(),


                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void BA_Personal_visit_call(string empcode, string postBased, string division_id, string from_dt, string to_dt, string sessionId)
        {
            RValue stateNotes = new RValue();
            ba_personalVst_data_list val = new ba_personalVst_data_list();
            List<ba_personalVst_data> vallist = new List<ba_personalVst_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = empcode + "~" + postBased + "~" + division_id + "~" + from_dt + "~" + to_dt;
                    dt = db.get_ba_new_method("7", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new ba_personalVst_data()
                            {
                                Cust_name = dr[0].ToString(),
                                phone_no = dr[1].ToString(),
                                BRANCH_ID = dr[2].ToString(),
                                BRANCH_NAME = dr[3].ToString(),
                                numberof_call = dr[4].ToString(),
                                last_remark = dr[5].ToString(),
                                last_respose = dr[6].ToString(),


                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void BA_Ashirvad_call(string empcode, string postBased, string division_id, string sessionId)
        {
            RValue stateNotes = new RValue();
            ba_Ashirvad_data_list val = new ba_Ashirvad_data_list();
            List<ba_Ashirvad_data> vallist = new List<ba_Ashirvad_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = empcode + "~" + postBased + "~" + division_id;
                    dt = db.get_ba_new_method("8", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new ba_Ashirvad_data()
                            {
                                center_head = dr[0].ToString(),
                                mobile = dr[1].ToString(),
                                ch_clientid = dr[2].ToString(),
                                BRANCH_NAME = dr[3].ToString(),
                                numberof_call = dr[4].ToString(),
                                last_remark = dr[5].ToString(),
                                last_respose = dr[6].ToString(),


                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void BA_lead_call(string empcode, string postBased, string division_id, string from_dt, string to_dt, string sessionId)
        {
            RValue stateNotes = new RValue();
            ba_lead_data_list val = new ba_lead_data_list();
            List<ba_lead_data> vallist = new List<ba_lead_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = empcode + "~" + postBased + "~" + division_id + "~" + from_dt + "~" + to_dt;
                    dt = db.get_ba_new_method("9", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new ba_lead_data()
                            {
                                refe_name = dr[0].ToString(),
                                ref_phn1 = dr[1].ToString(),
                                ref_phn2 = dr[2].ToString(),
                                BRANCH_id = dr[3].ToString(),
                                BRANCH_NAME = dr[4].ToString(),
                                BA_code = dr[5].ToString(),
                                numberof_call = dr[6].ToString(),
                                last_remark = dr[7].ToString(),
                                last_respose = dr[8].ToString(),


                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void BA_INACTIVE_BA_Call(string empcode, string postBased, string division_id, string sessionId)
        {
            RValue stateNotes = new RValue();
            ba_inacive_data_list val = new ba_inacive_data_list();
            List<ba_inacive_data> vallist = new List<ba_inacive_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = empcode + "~" + "2" + "~" + division_id;
                    dt = db.get_ba_new_method("11", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new ba_inacive_data()
                            {
                                BAcode = dr[0].ToString(),
                                BA_name = dr[1].ToString(),
                                phone1 = dr[2].ToString(),
                                numberof_call = dr[3].ToString(),
                                last_remark = dr[4].ToString(),
                                last_respose = dr[5].ToString()

                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void BA_call_updation(string empcode, string module_id, string uniqueID, string response, string remark, string sessionId)
        {
            RValue stateNotes = new RValue();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    String data = empcode + "~" + module_id + "~" + uniqueID + "~" + response + "~" + remark;
                    dt = db.get_ba_new_method("10", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() == "111"))
                    {
                        stateNotes.result = "Successfully Updated";
                        stateNotes.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "Something went wrong...";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));
        }

        [WebMethod]
        public void getBAcode_Approve(string empcode, string post_id, string branch_id, string sessionId)
        {
            RValue stateNotes = new RValue();
            ba_code_data_list val = new ba_code_data_list();
            List<ba_code_data> vallist = new List<ba_code_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = empcode + "~" + post_id + "~" + branch_id;
                    dt = db.get_ba_new_method("13", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new ba_code_data()
                            {
                                ba_code = dr[0].ToString(),
                                Ba_codeData = dr[1].ToString(),
                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void getBAcode_Approve_data(string bacode, string sessionId)
        {
            RValue stateNotes = new RValue();
            ba_code_approve_data val = new ba_code_approve_data();

            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    String data = bacode;
                    dt = db.get_ba_new_method("12", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        val.B_state_id = dt.Rows[0][0].ToString();
                        val.B_dist_id = dt.Rows[0][1].ToString();
                        val.bank_id = dt.Rows[0][2].ToString();
                        val.Bank_branchName = dt.Rows[0][3].ToString();
                        val.ifsc_code = dt.Rows[0][4].ToString();
                        val.acc_type = dt.Rows[0][5].ToString();
                        val.Account_name = dt.Rows[0][6].ToString();
                        val.cust_name = dt.Rows[0][7].ToString();
                        val.B_state_name = dt.Rows[0][8].ToString();
                        val.B_district_name = dt.Rows[0][9].ToString();
                        val.bankname = dt.Rows[0][10].ToString();
                        val.beneficiary_account = dt.Rows[0][11].ToString();
                        val.mobile_number = dt.Rows[0][12].ToString();
                        val.ba_name = dt.Rows[0][13].ToString();
                        val.address = dt.Rows[0][14].ToString();
                        val.pin_code = dt.Rows[0][15].ToString();
                        val.gender = dt.Rows[0][16].ToString();
                        val.age = dt.Rows[0][17].ToString();
                        val.Cp_state_id = dt.Rows[0][18].ToString();
                        val.Cp_district_id = dt.Rows[0][19].ToString();
                        val.p_qfn_id = dt.Rows[0][20].ToString();
                        val.occuptn_id = dt.Rows[0][21].ToString();
                        val.DOB = dt.Rows[0][22].ToString();
                        val.C_state_name = dt.Rows[0][23].ToString();
                        val.C_district_name = dt.Rows[0][24].ToString();
                        val.post_office = dt.Rows[0][25].ToString();
                        val.pan_no = dt.Rows[0][26].ToString();
                        val.branchname = dt.Rows[0][27].ToString();
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found!";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void get_BA_documents(string bacode, string doc_type, string sessionId)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            RValue stateNotes = new RValue();

            if (isSessionValid(sessionId) == "1")
            {
                string data, DocFileBARenuwal, prof;
                DataTable dt = new DataTable();
                Doc_status val = new Doc_status();

                try
                {
                    data = bacode + "~" + doc_type;
                    dt = db.get_ba_new_method("14", data);
                    if ((dt.Rows[0][0].ToString() == "111") && (String.IsNullOrEmpty(dt.Rows[0][1].ToString()) == false))
                    {
                        prof = bacode + "-" + doc_type;
                        byte[] s;
                        s = (byte[])dt.Rows[0][1];
                        DocFileBARenuwal = "BAdoc_" + prof + "-doc.jpg";
                        if (DownloadFile(DocFileBARenuwal, s))
                        {
                            val.status = "111";
                            val.result = "Success!";
                            val.filename = DocFileBARenuwal;
                        }
                        else
                        {
                            stateNotes.status = "222";
                            stateNotes.result = "error!";
                        }
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found!";
                    }

                }
                catch (Exception ex)
                {
                    stateNotes.result = "Exception : " + ex.Message;
                    stateNotes.status = "666";
                }
                if (val.status == "111")
                {
                    Context.Response.Write(js.Serialize(val));
                }
                else
                {
                    Context.Response.Write(js.Serialize(stateNotes));
                }
            }
            else
            {
                stateNotes.result = "Session Expired";
                stateNotes.status = "555";
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }

        public bool DownloadFile(string fn, byte[] s)
        {
            System.Web.HttpResponse Response = System.Web.HttpContext.Current.Response;
            try
            {
                using (Stream file = File.OpenWrite(Server.MapPath("~/Images/" + fn)))
                {
                    file.Write(s, 0, s.Length);

                }



                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        [WebMethod]
        public void deleteDownloadFile(string fname)
        {
            System.IO.File.Delete(Server.MapPath("~/Images/" + fname));
        }

        [WebMethod]
        public void BA_greetings_BA_Call(string empcode, string greeting_type, string postBased, string division_id, string sessionId)
        {
            RValue stateNotes = new RValue();

            ba_bitthday_data_list val = new ba_bitthday_data_list();
            List<ba_bitthday_data> vallist = new List<ba_bitthday_data>();

            ba_wedding_data_list val1 = new ba_wedding_data_list();
            List<ba_wedding_data> vallist1 = new List<ba_wedding_data>();

            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    String data = empcode + "~" + postBased + "~" + division_id;

                    if (greeting_type == "1")
                    {// birthday
                        dt = db.get_ba_new_method("15", data);


                        if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                vallist.Add(new ba_bitthday_data()
                                {
                                    BA_name = dr[0].ToString(),
                                    bacode = dr[1].ToString(),
                                    phone1 = dr[2].ToString(),
                                    dob = dr[3].ToString(),
                                    branch_id = dr[4].ToString(),
                                    branch_name = dr[5].ToString(),

                                });

                            }
                            val.dtlllist = vallist;
                            val.result = "success";
                            val.status = "111";
                        }
                        else
                        {
                            stateNotes.result = "No data found!";
                            stateNotes.status = "222";
                        }

                    }
                    else if (greeting_type == "2")
                    {// wedding day
                        dt = db.get_ba_new_method("16", data);

                        if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                        {
                            foreach (DataRow dr in dt.Rows)
                            {
                                vallist1.Add(new ba_wedding_data()
                                {
                                    BA_name = dr[0].ToString(),
                                    bacode = dr[1].ToString(),
                                    phone1 = dr[2].ToString(),
                                    dob = dr[3].ToString(),
                                    branch_id = dr[4].ToString(),
                                    branch_name = dr[5].ToString(),

                                });

                            }
                            val1.dtlllist = vallist1;
                            val1.result = "success";
                            val1.status = "111";
                        }
                        else
                        {
                            stateNotes.result = "No data found!";
                            stateNotes.status = "222";
                        }

                    }

                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else if (val1.status == "111")
            {
                Context.Response.Write(js.Serialize(val1));

            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }

        }

        [WebMethod]
        public void BA_greeting_updation(string empcode, string greeting_type, string bacode, string sessionId)
        {
            RValue stateNotes = new RValue();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            String data = "";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    if (greeting_type == "1")
                    {

                        data = empcode + "~8~" + bacode;
                    }
                    else if (greeting_type == "2")
                    {
                        data = empcode + "~9~" + bacode;
                    }


                    dt = db.get_ba_new_method("10", data);

                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() == "111"))
                    {
                        stateNotes.result = "Successfully Updated";
                        stateNotes.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "Something went wrong...";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));
        }

        [WebMethod]
        public void bacode_approval_confirmation(string bacode, string beneficiaryAcno, string mob_num, string empcode, string pan_num, string sessionId)
        {
            RValue stateNotes = new RValue();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    string data = bacode + "~" + beneficiaryAcno + "~" + mob_num + "~" + empcode + "~" + pan_num;
                    dt = db.get_ba_new_method("17", data);
                    if ((dt.Rows.Count > 0) && ((dt.Rows[0][0].ToString() == "111") || dt.Rows[0][0].ToString() == "333"))
                    {
                        stateNotes.result = dt.Rows[0][1].ToString();
                        stateNotes.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "Something went wrong..";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));
        }

        [WebMethod]
        public void bacode_approval_rejection(string bacode, string empcode, string reason, string sessionId)
        {
            RValue stateNotes = new RValue();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    string data = bacode + "~" + empcode + "~" + reason;
                    dt = db.get_ba_new_method("18", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() == "111"))
                    {
                        stateNotes.result = dt.Rows[0][1].ToString();
                        stateNotes.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "something went wrong";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));
        }

        [WebMethod]
        public void get_moratorium_get_custid(string empcode, string calltype, string branchid, string sessionId)
        {
            RValue stateNotes = new RValue();
            moratorium_cust_data_list val = new moratorium_cust_data_list();
            List<moratorium_cust_data> vallist = new List<moratorium_cust_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    string data = empcode + "~" + branchid;

                    if (calltype == "1")
                    {
                        dt = db.get_Function_new_mobility("85", data);
                    }
                    else if (calltype == "2")
                    {
                        dt = db.get_Function_new_mobility("86", data);
                    }

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new moratorium_cust_data()
                            {
                                cust_id_value = dr[0].ToString(),
                                cust_idname = dr[1].ToString(),


                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }

        [WebMethod]
        public void get_moratorium_get_plegnum(string empcode, string custid, string sessionId)
        {
            RValue stateNotes = new RValue();
            moratorium_plegdata_list val = new moratorium_plegdata_list();
            List<moratorium_plegdata> vallist = new List<moratorium_plegdata>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    string data = empcode + "~" + custid;


                    dt = db.get_Function_new_mobility("87", data);


                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new moratorium_plegdata()
                            {
                                plenum_value = dr[0].ToString(),
                                pleg_numname = dr[1].ToString(),


                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }

        [WebMethod]
        public void get_moratorium_get_autodata(string empcode, string plegnum, string sessionId)
        {
            RValue stateNotes = new RValue();
            moratorium_autodata val = new moratorium_autodata();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    string data = empcode + "~" + plegnum;


                    dt = db.get_Function_new_mobility("88", data);


                    if (dt.Rows.Count > 0)
                    {
                        val.cust_name = dt.Rows[0][0].ToString();
                        val.phone_no = dt.Rows[0][1].ToString();
                        val.address = dt.Rows[0][2].ToString();
                        val.required_amount = dt.Rows[0][3].ToString();
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }

        [WebMethod]
        public void get_moratorium_save(string empcode, string call_type, string call_status, string reqd_amt, string plegnum, string remaindCall_dt, string remark, string sessionId)
        {
            RValue stateNotes = new RValue();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    string data = empcode + "~" + call_type + "~" + call_status + "~" + reqd_amt + "~" + plegnum + "~" + remaindCall_dt + "~" + remark;

                    dt = db.get_Function_new_mobility("89", data);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() == "111"))
                    {

                        stateNotes.result = "success";
                        stateNotes.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "something went wrong..";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }


            Context.Response.Write(js.Serialize(stateNotes));

        }

        [WebMethod]
        public void get_morotorium_report(string empcode, string postbased, string division_id, string sessionId)
        {
            RValue stateNotes = new RValue();
            morotorium_report_data_list val = new morotorium_report_data_list();
            List<morotorium_report_data> vallist = new List<morotorium_report_data>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    string data = empcode + "~" + division_id;
                    if (postbased == "1")
                    {
                        dt = db.get_Function_new_mobility("90", data);
                    }
                    else if (postbased == "2")
                    {
                        dt = db.get_Function_new_mobility("91", data);
                    }
                    else if (postbased == "3")
                    {
                        dt = db.get_Function_new_mobility("92", data);
                    }
                    else if (postbased == "4")
                    {
                        dt = db.get_Function_new_mobility("93", data);
                    }
                    else if (postbased == "5")
                    {
                        dt = db.get_Function_new_mobility("94", data);
                    }

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new morotorium_report_data()
                            {
                                division_id = dr[0].ToString(),
                                division_name = dr[1].ToString(),
                                Tot_moritum_avaid_cust = dr[2].ToString(),
                                called = dr[3].ToString(),
                                not_called = dr[4].ToString(),
                                Today_reduction = dr[5].ToString(),
                                MTD_reduction = dr[6].ToString(),
                                Pending = dr[7].ToString(),


                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }

        /********************************************* Takeover Report - BEGIN - 31-Aug-2021 *********************************************/
        public class TakeoverData
        {
            public string ID { get; set; }
            public string NAME { get; set; }
            public string TOTAL_BRANCHES { get; set; }
            public string TAKEOVER_BRANCHES { get; set; }
            public string REQUESTED { get; set; }
            public string RECOMMENDED { get; set; }
            public string APPROVED { get; set; }
            public string APPR_NETWT { get; set; }
            public string APPR_NET_AMNT { get; set; }
        }

        public class TakeoverResultData
        {
            public List<TakeoverData> TakeoverData { get; set; }
            public string Result { get; set; }
            public string Status { get; set; }
        }
        public class TakeoverBranchData
        {
            public string CUST_ID { get; set; }
            public string CUST_NAME { get; set; }
            public string REQ_DT { get; set; }
            public string TAKEOVER_AMT { get; set; }
            public string REC_DT { get; set; }
            public string APPR_DT { get; set; }
            public string STATUS { get; set; }
            public string GROSS_WT { get; set; }
            public string NETWT { get; set; }
            public string SCHEME_NM { get; set; }
        }

        public class TakeoverBranchResultData
        {
            public List<TakeoverBranchData> TakeoverBranchData { get; set; }
            public string Result { get; set; }
            public string Status { get; set; }
        }

        [WebMethod]
        public void takeoverTotalConsolidated(string data) // data <-- Encrypt(sessionId~drillDown~placeId)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            string decryptedData = "";
            DataTable dt = new DataTable();
            TakeoverResultData resultData = new TakeoverResultData();
            resultData.TakeoverData = new List<TakeoverData>();

            try
            {
                decryptedData = Decrypt(data);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {
                    switch (dataArray[1])
                    {
                        case "0": // Total
                            dt = db.callToProcMobAppTakeoverRpt("1", dataArray[2]);
                            break;
                        case "1": // Zone
                            dt = db.callToProcMobAppTakeoverRpt("6", dataArray[2]);
                            break;
                        case "2": // Region
                            dt = db.callToProcMobAppTakeoverRpt("7", dataArray[2]);
                            break;
                        case "3": // Area
                            dt = db.callToProcMobAppTakeoverRpt("8", dataArray[2]);
                            break;
                        case "4": // Branch
                            dt = db.callToProcMobAppTakeoverRpt("9", dataArray[2]);
                            break;
                    }

                    if (dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];

                        TakeoverData result = new TakeoverData();
                        result.ID = "";
                        result.NAME = "";
                        result.TAKEOVER_BRANCHES = dr["TAKEOVER_BRANCHES"].ToString();
                        result.REQUESTED = dr["REQUESTED"].ToString();
                        result.RECOMMENDED = dr["RECOMMENDED"].ToString();
                        result.APPROVED = dr["APPROVED"].ToString();
                        result.APPR_NETWT = dr["APPR_NETWT"].ToString();
                        result.APPR_NET_AMNT = dr["APPR_NET_AMNT"].ToString();
                        result.TOTAL_BRANCHES = dr["TOTAL_BRANCHES"].ToString();

                        resultData.TakeoverData.Add(result);
                        resultData.Result = "Data found";
                        resultData.Status = "111";
                    }
                    else
                    {
                        resultData.Result = "No data found";
                        resultData.Status = "222";
                    }
                }
                else
                {
                    resultData.Result = "Session Expired!";
                    resultData.Status = "555";
                }
            }
            catch (Exception)
            {
                resultData.Result = "Something went wrong!";
                resultData.Status = "000";
            }

            Context.Response.Write(js.Serialize(resultData));
        }

        [WebMethod]
        public void takeoverPlacewise(string data) // data <-- Encrypt(sessionId~drillDown~placeId)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            string decryptedData = "";
            DataTable dt = new DataTable();
            TakeoverResultData resultData = new TakeoverResultData();
            resultData.TakeoverData = new List<TakeoverData>();

            try
            {
                decryptedData = Decrypt(data);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {
                    switch (dataArray[1])
                    {
                        case "1": // Zonewise
                            dt = db.callToProcMobAppTakeoverRpt("2", dataArray[2]);
                            break;
                        case "2": // Regionwise
                            dt = db.callToProcMobAppTakeoverRpt("3", dataArray[2]);
                            break;
                        case "3": // Areawise
                            dt = db.callToProcMobAppTakeoverRpt("4", dataArray[2]);
                            break;
                        case "4": // Branchwise
                            dt = db.callToProcMobAppTakeoverRpt("5", dataArray[2]);
                            break;
                    }

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            TakeoverData result = new TakeoverData();
                            result.ID = dr["ID"].ToString();
                            result.NAME = dr["PLACE_NAME"].ToString();
                            result.TAKEOVER_BRANCHES = dr["TAKEOVER_BRANCHES"].ToString();
                            result.REQUESTED = dr["REQUESTED"].ToString();
                            result.RECOMMENDED = dr["RECOMMENDED"].ToString();
                            result.APPROVED = dr["APPROVED"].ToString();
                            result.APPR_NETWT = dr["APPR_NETWT"].ToString();
                            result.APPR_NET_AMNT = dr["APPR_NET_AMNT"].ToString();

                            if (dataArray[1] == "4")
                            {
                                result.TOTAL_BRANCHES = "";
                            }
                            else
                            {
                                result.TOTAL_BRANCHES = dr["TOTAL_BRANCHES"].ToString();
                            }

                            resultData.TakeoverData.Add(result);
                        }

                        resultData.Result = "Data found";
                        resultData.Status = "111";
                    }
                    else
                    {
                        resultData.Result = "No data found";
                        resultData.Status = "222";
                    }
                }
                else
                {
                    resultData.Result = "Session Expired!";
                    resultData.Status = "555";
                }
            }
            catch (Exception)
            {
                resultData.Result = "Something went wrong!";
                resultData.Status = "000";
            }

            Context.Response.Write(js.Serialize(resultData));
        }

        [WebMethod]
        public void takeoverBranchDetail(string data) // data <-- Encrypt(sessionId~branchId)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            string decryptedData = "";
            DataTable dt = new DataTable();
            TakeoverBranchResultData resultData = new TakeoverBranchResultData();
            resultData.TakeoverBranchData = new List<TakeoverBranchData>();

            try
            {
                decryptedData = Decrypt(data);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {
                    dt = db.callToProcMobAppTakeoverRpt("10", dataArray[1]);

                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            TakeoverBranchData result = new TakeoverBranchData();
                            result.CUST_ID = dr["CUST_ID"].ToString();
                            result.CUST_NAME = dr["CUST_NAME"].ToString();
                            result.REQ_DT = dr["REQ_DT"].ToString();
                            result.TAKEOVER_AMT = dr["TAKEOVER_AMT"].ToString();
                            result.REC_DT = dr["REC_DT"].ToString();
                            result.APPR_DT = dr["APPR_DT"].ToString();
                            result.STATUS = dr["STATUS"].ToString();
                            result.GROSS_WT = dr["GROSS_WT"].ToString();
                            result.NETWT = dr["NETWT"].ToString();
                            result.SCHEME_NM = dr["SCHEME_NM"].ToString();

                            resultData.TakeoverBranchData.Add(result);
                        }

                        resultData.Result = "Data found";
                        resultData.Status = "111";
                    }
                    else
                    {
                        resultData.Result = "No data found";
                        resultData.Status = "222";
                    }
                }
                else
                {
                    resultData.Result = "Session Expired!";
                    resultData.Status = "555";
                }
            }
            catch (Exception)
            {
                resultData.Result = "Something went wrong!";
                resultData.Status = "000";
            }

            Context.Response.Write(js.Serialize(resultData));
        }

        public string Decrypt(string cipherText) // Webservice
        {
            var keybytes = Encoding.UTF8.GetBytes("8080808080808080");
            var iv = Encoding.UTF8.GetBytes("8080808080808080");

            var encrypted = Convert.FromBase64String(cipherText);
            var decriptedFromJavascript = DecryptStringFromBytes(encrypted, keybytes, iv);
            return string.Format(decriptedFromJavascript);
        }

        private static string DecryptStringFromBytes(byte[] cipherText, byte[] key, byte[] iv)
        {
            // Check arguments.  
            if (cipherText == null || cipherText.Length <= 0)
            {
                throw new ArgumentNullException("cipherText");
            }
            if (key == null || key.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }
            if (iv == null || iv.Length <= 0)
            {
                throw new ArgumentNullException("key");
            }

            // Declare the string used to hold  
            // the decrypted text.  
            string plaintext = null;

            // Create an RijndaelManaged object  
            // with the specified key and IV.  
            using (var rijAlg = new RijndaelManaged())
            {
                //Settings  
                rijAlg.Mode = CipherMode.CBC;
                rijAlg.Padding = PaddingMode.PKCS7;
                rijAlg.FeedbackSize = 128;

                rijAlg.Key = key;
                rijAlg.IV = iv;

                // Create a decrytor to perform the stream transform.  
                var decryptor = rijAlg.CreateDecryptor(rijAlg.Key, rijAlg.IV);
                try
                {
                    // Create the streams used for decryption.  
                    using (var msDecrypt = new MemoryStream(cipherText))
                    {
                        using (var csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                        {
                            using (var srDecrypt = new StreamReader(csDecrypt))
                            {
                                // Read the decrypted bytes from the decrypting stream  
                                // and place them in a string.  
                                plaintext = srDecrypt.ReadToEnd();
                            }
                        }
                    }
                }
                catch
                {
                    plaintext = "keyError";
                }
            }
            return plaintext;
        }

        /********************************************** Takeover Report - END - 31-Aug-2021 **********************************************/


        /*__________________________________________________Back gold Two wheeler loan_____________________*/


        [WebMethod]
        public void goldBackedDoorStepSchedule(string indata, string sessionId)
        {
            RValue stateNotes = new RValue();


            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {
                    dt = db.get_Function_new_mobility("98", indata);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() == "111"))
                    {
                        stateNotes.result = "Successfully Completed...";
                        stateNotes.status = "111";
                    }

                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));
        }

        public class BranchDetails
        {
            public string BRANCH_ID { get; set; }

            public string BRANCH_NAME { get; set; }

        }
        public class branchlist
        {
            public List<BranchDetails> branchdata { get; set; }
            public string status { get; set; }

            public string result { get; set; }

        }




        public class DistrictDetails
        {
            public string district_id { get; set; }

            public string districtname { get; set; }

        }

        public class DistrictDetailsnew
        {
            public string district_id { get; set; }



            public string status { get; set; }

            public string result { get; set; }
        }
        public class Districtlist
        {
            public List<DistrictDetails> Districtdata { get; set; }
            public string status { get; set; }

            public string result { get; set; }

        }


        public class StateidDetails
        {
            public string state_id { get; set; }

            public string state_name { get; set; }

        }
        public class Stateidlist
        {
            public List<StateidDetails> Statedata { get; set; }
            public string status { get; set; }

            public string result { get; set; }

        }



        [WebMethod]
        public void getDatalist_goldBacked(string indata, string indata1, string sessionId)
        {

            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            branchlist branchdtl = new branchlist();
            List<BranchDetails> branchval = new List<BranchDetails>();

            Districtlist disrictdtl = new Districtlist();
            List<DistrictDetails> districtval = new List<DistrictDetails>();

            Stateidlist statedtl = new Stateidlist();
            List<StateidDetails> stateval = new List<StateidDetails>();
            RValue stateNotes = new RValue();
            DistrictDetailsnew val = new DistrictDetailsnew();

            string flag = " ", indata1hold = " ";




            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    indata1hold = DecryptString(indata1);


                    if (indata1hold == "1")
                    {
                        flag = "101"; // state
                    }
                    else if (indata1hold == "2")
                    {
                        flag = "102"; // district
                    }
                    else if (indata1hold == "3")
                    {
                        flag = "99"; // branch
                    }
                    else if (indata1hold == "4")
                    {
                        flag = "100"; // District_id against branchid
                    }
                    else
                    {
                        stateNotes.status = "999";
                        stateNotes.result = "Invalid Inputs";
                    }



                    if (stateNotes.status != "999")
                    {
                        dt = db.get_Function_new_mobility(flag, indata);


                        if (dt.Rows.Count > 0)
                        {


                            if (indata1hold == "1")
                            {

                                stateval.Add(new StateidDetails()
                                {
                                    state_id = "0",
                                    state_name = "Select State"
                                });

                                foreach (DataRow dr in dt.Rows)
                                {
                                    stateval.Add(new StateidDetails()
                                    {
                                        state_id = dr[0].ToString(),
                                        state_name = dr[1].ToString(),
                                    });
                                }
                                statedtl.Statedata = stateval;
                                statedtl.status = "111";
                                statedtl.result = "success";
                            }
                            else if (indata1hold == "2")
                            {

                                districtval.Add(new DistrictDetails()
                                {
                                    district_id = "0",
                                    districtname = "Select District",
                                });

                                foreach (DataRow dr in dt.Rows)
                                {
                                    districtval.Add(new DistrictDetails()
                                    {
                                        district_id = dr[0].ToString(),
                                        districtname = dr[1].ToString(),
                                    });
                                }
                                disrictdtl.Districtdata = districtval;
                                disrictdtl.status = "111";
                                disrictdtl.result = "success";
                            }
                            else if (indata1hold == "3")
                            {
                                branchval.Add(new BranchDetails()
                                {
                                    BRANCH_ID = "0",
                                    BRANCH_NAME = "Select Branch",
                                });

                                foreach (DataRow dr in dt.Rows)
                                {
                                    branchval.Add(new BranchDetails()
                                    {
                                        BRANCH_ID = dr[0].ToString(),
                                        BRANCH_NAME = dr[1].ToString(),
                                    });
                                }
                                branchdtl.branchdata = branchval;
                                branchdtl.status = "111";
                                branchdtl.result = "success";
                            }
                            else if (indata1hold == "4")
                            {


                                val.district_id = dt.Rows[0][1].ToString();
                                val.status = "111";
                                val.result = "success";

                            }

                        }

                        else
                        {
                            stateNotes.status = "222";
                            stateNotes.result = "No data found";
                        }

                    }

                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }
            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }
            if (statedtl.status == "111")
            {

                Context.Response.Write(js.Serialize(statedtl));
            }
            else if (disrictdtl.status == "111")
            {

                Context.Response.Write(js.Serialize(disrictdtl));
            }
            else if (branchdtl.status == "111")
            {

                Context.Response.Write(js.Serialize(branchdtl));
            }
            else if (val.status == "111")
            {

                Context.Response.Write(js.Serialize(val));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        private string DecryptString(string encrString)
        {
            byte[] b;
            string decrypted;
            try
            {
                b = Convert.FromBase64String(encrString);
                decrypted = System.Text.ASCIIEncoding.ASCII.GetString(b);
            }
            catch (FormatException fe)
            {
                decrypted = "";
            }
            return decrypted;
        }




        //Script Approval





        public class Scriptapproval_dropdownbranch_form
        {

            public List<Scriptapproval_dropdownbranch_dtl> dtlllist { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        public class Scriptapproval_dropdownbranch_dtl
        {
            public string id { get; set; }
            public string name { get; set; }


        }


        [WebMethod]
        public void Scriptapproval_dropdownbranch(int flag, string data, string sessionId)
        {
            RValue stateNotes = new RValue();
            Scriptapproval_dropdownbranch_form val = new Scriptapproval_dropdownbranch_form();
            List<Scriptapproval_dropdownbranch_dtl> vallist = new List<Scriptapproval_dropdownbranch_dtl>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {



                    dt = db.executeQuery(flag, data);


                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new Scriptapproval_dropdownbranch_dtl()
                            {
                                id = dr[0].ToString(),
                                name = dr[1].ToString()



                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }
        public class Scriptapproval_CheckUserPost_form
        {

            public List<Scriptapproval_CheckUserPost_dtl> dtlllist { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        public class Scriptapproval_CheckUserPost_dtl
        {
            public string outresult { get; set; }


        }






        [WebMethod]
        public void Scriptapproval_CheckUserPost(int flag, string data, string sessionId)
        {
            RValue stateNotes = new RValue();
            Scriptapproval_CheckUserPost_form val = new Scriptapproval_CheckUserPost_form();
            List<Scriptapproval_CheckUserPost_dtl> vallist = new List<Scriptapproval_CheckUserPost_dtl>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {



                    dt = db.executeQuery(flag, data);


                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new Scriptapproval_CheckUserPost_dtl()
                            {
                                outresult = dr[0].ToString()



                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }
        public class Scriptapproval_GetTble_form
        {

            public List<Scriptapproval_GetTble_dtl> dtlllist { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        public class Scriptapproval_GetTble_dtl
        {
            public string SeqNo { get; set; }
            public string userid { get; set; }
            public string empName { get; set; }
            public string TLead { get; set; }
            public string UPDate { get; set; }
            public string IsRecc { get; set; }
            public string Priority { get; set; }
            public string Reason { get; set; }
            public string TleadApDate { get; set; }
            public string tl_remark { get; set; }
            public string AHApproval { get; set; }
            public string recom_dt { get; set; }
            public string recom_remark { get; set; }





        }






        [WebMethod]
        public void Scriptapproval_GetTble(int flag, string data, string sessionId)
        {
            RValue stateNotes = new RValue();
            Scriptapproval_GetTble_form val = new Scriptapproval_GetTble_form();
            List<Scriptapproval_GetTble_dtl> vallist = new List<Scriptapproval_GetTble_dtl>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {



                    dt = db.executeQuery(flag, data);


                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new Scriptapproval_GetTble_dtl()
                            {


                                SeqNo = dr[0].ToString(),
                                userid = dr[1].ToString(),
                                empName = dr[2].ToString(),
                                TLead = dr[3].ToString(),
                                UPDate = dr[4].ToString(),
                                IsRecc = dr[5].ToString(),
                                Priority = dr[6].ToString(),
                                Reason = dr[7].ToString(),
                                TleadApDate = dr[9].ToString(),
                                tl_remark = dr[10].ToString(),
                                AHApproval = dr[4].ToString(),
                                recom_dt = dr[4].ToString(),
                                recom_remark = dr[4].ToString(),



                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }

        public class Scriptapproval_getScriptdtls_form
        {

            public List<Scriptapproval_getScriptdtls_dtl> dtlllist { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        public class Scriptapproval_getScriptdtls_dtl
        {
            public string outresult { get; set; }


        }






        [WebMethod]
        public void Scriptapproval_getScriptdtls(int flag, string data, string sessionId)
        {
            RValue stateNotes = new RValue();
            Scriptapproval_getScriptdtls_form val = new Scriptapproval_getScriptdtls_form();
            List<Scriptapproval_getScriptdtls_dtl> vallist = new List<Scriptapproval_getScriptdtls_dtl>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {



                    dt = db.executeQuery(flag, data);


                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new Scriptapproval_getScriptdtls_dtl()
                            {
                                outresult = dr[0].ToString()



                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }

        public class Scriptapproval_Report_form
        {

            public List<Scriptapproval_Report_dtl> dtlllist { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        public class Scriptapproval_Report_dtl
        {
            public string seq_no { get; set; }
            public string reason { get; set; }
            public string emp_name { get; set; }
            public string status { get; set; }
            public string upload_dt { get; set; }
            public string type { get; set; }


        }



        [WebMethod]
        public void Scriptapproval_Report(int flag, string data, string sessionId)
        {
            RValue stateNotes = new RValue();
            Scriptapproval_Report_form val = new Scriptapproval_Report_form();
            List<Scriptapproval_Report_dtl> vallist = new List<Scriptapproval_Report_dtl>();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {



                    dt = db.executeQuery(flag, data);


                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            vallist.Add(new Scriptapproval_Report_dtl()
                            {
                                seq_no = dr[0].ToString(),
                                reason = dr[1].ToString(),
                                emp_name = dr[2].ToString(),
                                status = dr[3].ToString(),
                                upload_dt = dr[4].ToString(),
                                type = dr[5].ToString()




                            });

                        }
                        val.dtlllist = vallist;
                        val.result = "success";
                        val.status = "111";
                    }
                    else
                    {
                        stateNotes.result = "No data found";
                        stateNotes.status = "222";
                    }
                }
                else
                {
                    stateNotes.result = "Session Expired!";
                    stateNotes.status = "555";
                }
            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        public class db_script_photo
        {
            public string status { get; set; }
            public string image { get; set; }
        }



        [WebMethod]
        public void get_marketingdoc(int flag, string ticketno) // to get KYC_PERSONAL details in a single click
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";



            DataTable dt = new DataTable();
            DataTable[] result = new DataTable[2];
            db_script_photo Out_result = new db_script_photo();
            string DocFilekycpersonal = "";
            byte[] s;



            try
            {

                dt = db.executeQuery(flag, ticketno);



                if (dt.Rows.Count > 0)
                {
                    s = (byte[])dt.Rows[0][2];
                    string str = Convert.ToBase64String(s);
                    DocFilekycpersonal = ticketno + "-DB.jpg";
                    // if (DownloadFile(DocFilekycpersonal, s))
                    // {
                    Out_result.image = str;
                    Out_result.status = "111";
                    //  }

                    //else
                    //{
                    //   Out_result.status = "222";
                    //}
                }
                else
                {
                    Out_result.status = "222";
                }
            }
            catch (Exception e)
            {
                Out_result.status = "666";
                throw e;

            }
            Context.Response.Write(js.Serialize(Out_result));




        }



        //********************************************PAN CARD APPROVAL 104793 ****************//

        [WebMethod]
        public void getBranchAginstPost(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            branchlist branchdtl = new branchlist();
            List<BranchDetails> branchval = new List<BranchDetails>();
            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {
                    string Indata1 = dataArray[1] + "~" + dataArray[2];
                    dt = db.get_ba_new_method("19", Indata1);
                    if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() != "222"))
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            branchval.Add(new BranchDetails()
                            {
                                BRANCH_ID = dr[0].ToString(),
                                BRANCH_NAME = dr[1].ToString(),
                            });
                        }
                        branchdtl.branchdata = branchval;
                        branchdtl.status = "111";
                        branchdtl.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (branchdtl.status == "111")
            {

                Context.Response.Write(js.Serialize(branchdtl));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        public class Custid_autodata
        {
            public string AutoFillSplitdata { get; set; }

            public string Cust_id { get; set; }

        }
        public class Custid_autodatalist
        {
            public List<Custid_autodata> autodata { get; set; }
            public string status { get; set; }

            public string result { get; set; }

        }


        [WebMethod]
        public void getAccountFillData(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            Custid_autodatalist atodtl = new Custid_autodatalist();
            List<Custid_autodata> autoval = new List<Custid_autodata>();
            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {
                    string Indata1 = dataArray[1];
                    dt = db.get_ba_new_method("20", Indata1);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            autoval.Add(new Custid_autodata()
                            {
                                AutoFillSplitdata = dr[0].ToString(),
                                Cust_id = dr[1].ToString(),
                            });
                        }
                        atodtl.autodata = autoval;
                        atodtl.status = "111";
                        atodtl.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (atodtl.status == "111")
            {

                Context.Response.Write(js.Serialize(atodtl));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        [WebMethod]
        public void pancardApprovalConfirm(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            RValue stateNotes = new RValue();
            solution_infini_flag.mana.SMSTool sms = new solution_infini_flag.mana.SMSTool();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('$');

                if (isSessionValid(dataArray[0]) == "1")
                {
                    dt = db.get_ba_new_method("21", dataArray[1]);
                    if (dt.Rows[0][0].ToString() == "111")
                    {
                        stateNotes.status = "111";
                        //stateNotes.result = dt.Rows[0][1].ToString();
                        if ((dt.Rows[0][1].ToString() == "RRR") || (dt.Rows[0][1].ToString() == "RWW"))
                        {
                            string[] dataArraynew = decryptedData.Split('~');
                            string newdata = dataArraynew[1] + "~" + dataArraynew[2];
                            dt1 = db.get_ba_new_method("22", newdata);
                            if (dt1.Rows[0][0].ToString() == "111")
                            {

                                MailMessage mailMessage = new MailMessage();
                                mailMessage.From = new MailAddress("compliancemail@manappuram.com");
                                mailMessage.To.Add(new MailAddress(dt1.Rows[0][1].ToString()));
                                //mailMessage.CC.Add(new MailAddress("helpdesk@manappuram.com"));

                                mailMessage.Subject = "PAN updated was rejected";
                                mailMessage.Body = dt1.Rows[0][4].ToString();
                                mailMessage.IsBodyHtml = true;
                                mailMessage.Priority = MailPriority.Normal;
                                SmtpClient smtpClient = new SmtpClient("smtp.office365.com", 587);
                                smtpClient.EnableSsl = true;
                                smtpClient.Timeout = 100000;
                                smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
                                smtpClient.UseDefaultCredentials = false;
                                smtpClient.Credentials = new NetworkCredential("compliancemail@manappuram.com", "HR@9850cb");
                                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
                                smtpClient.Send(mailMessage);
                                stateNotes.result = "Rejected Successfully";


                                //sms.Message = dt1.Rows[0][6].ToString();
                                //sms.mobileNumber = (long)Convert.ToDouble(dt1.Rows[0][5].ToString());
                                //sms.account_id = 4;
                                //string msgid = sms.SendSms();
                            }
                        }
                        else
                        {
                            stateNotes.result = "Approved Successfully";
                        }

                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }

                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process:" + ex;
            }

            Context.Response.Write(js.Serialize(stateNotes));

        }



        [WebMethod]
        public void get_PanCard_docView(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            RValue stateNotes = new RValue();

            string decryptedData = Decrypt(Indata);
            string[] dataArray = decryptedData.Split('~');
            string data, DocFileBARenuwal;
            DataTable dt = new DataTable();
            Doc_status val = new Doc_status();

            try
            {
                if (isSessionValid(dataArray[0]) == "1")
                {
                    dt = db.get_ba_new_method("23", dataArray[1]);
                    if (dt.Rows[0][0].ToString() == "111")
                    {
                        byte[] s;
                        s = (byte[])dt.Rows[0][1];
                        s = convertTiffToPdf(s);

                        //  DocFileBARenuwal = "PanCard" + dataArray[1] + "-doc.jpg";
                        DocFileBARenuwal = "PanCard" + dataArray[1] + "-doc.pdf";
                        if (DownloadFile(DocFileBARenuwal, s))
                        {
                            val.status = "111";
                            val.result = "Success!";
                            val.filename = DocFileBARenuwal;
                        }
                        else
                        {
                            stateNotes.status = "222";
                            stateNotes.result = "error!";
                        }
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found!";
                    }

                }
                else
                {
                    stateNotes.result = "Session Expired";
                    stateNotes.status = "555";
                    Context.Response.Write(js.Serialize(stateNotes));
                }

            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }
            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else
            {
                Context.Response.Write(js.Serialize(stateNotes));
            }


        }


        [WebMethod]
        public void docServer_delete(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";

            RValue stateNotes = new RValue();

            string decryptedData = Decrypt(Indata);
            string[] dataArray = decryptedData.Split('~');

            string data, DocFileBARenuwal;
            DataTable dt = new DataTable();
            Doc_status val = new Doc_status();

            try
            {
                deleteDownloadFile(dataArray[0]);
                stateNotes.result = "Success";
                stateNotes.status = "111";

            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));



        }



        //**********************************Leave Reprt*****************************

        public class leaveRow

        {

            public string sl_no { get; set; }

            public string from_date { get; set; }

            public string to_date { get; set; }

            public string leave_days { get; set; }
            public string leave_type { get; set; }

            public string leave_reason { get; set; }
        }



        public class leaveRow_Report

        {

            public List<leaveRow> leavedata { get; set; }

            public string status { get; set; }

            public string result { get; set; }

        }



        [WebMethod]
        public void getLeaveReport(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            leaveRow_Report atodtl = new leaveRow_Report();
            List<leaveRow> autoval = new List<leaveRow>();
            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('$');

                if (isSessionValid(dataArray[0]) == "1")

                {
                    string Indata1 = dataArray[1];
                    dt = db.get_Function_new_mobility("103", Indata1);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            autoval.Add(new leaveRow()
                            {
                                sl_no = dr[0].ToString(),
                                from_date = dr[1].ToString(),
                                to_date = dr[2].ToString(),
                                leave_days = dr[3].ToString(),
                                leave_type = dr[4].ToString(),
                                leave_reason = dr[5].ToString(),
                            });
                        }
                        atodtl.leavedata = autoval;
                        atodtl.status = "111";
                        atodtl.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (atodtl.status == "111")
            {

                Context.Response.Write(js.Serialize(atodtl));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }


        public class leaveOcnt
        {
            public string leavecount { get; set; }

            public string working_day { get; set; }

            public string status { get; set; }

            public string result { get; set; }
        }


        [WebMethod]
        public void getLeaveCnt(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            leaveOcnt atodtl = new leaveOcnt();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('$');

                if (isSessionValid(dataArray[0]) == "1")
                {
                    string Indata1 = dataArray[1];
                    dt = db.get_Function_new_mobility("104", Indata1);
                    if (dt.Rows[0][0].ToString() == "111")
                    {
                        atodtl.leavecount = dt.Rows[0][1].ToString();
                        atodtl.working_day = dt.Rows[0][2].ToString();
                        atodtl.status = "111";
                        atodtl.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (atodtl.status == "111")
            {

                Context.Response.Write(js.Serialize(atodtl));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        public class monthWise
        {
            public string paydate { get; set; }

            public string payDtls { get; set; }

        }
        public class monthWiseList
        {
            public List<monthWise> paydata { get; set; }
            public string status { get; set; }

            public string result { get; set; }

        }



        [WebMethod]
        public void getMonthWisePaySlip(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            monthWiseList monpaydtl = new monthWiseList();
            List<monthWise> payval = new List<monthWise>();
            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("9", dataArray[1], "");
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            payval.Add(new monthWise()
                            {
                                paydate = dr[0].ToString(),
                                payDtls = dr[1].ToString(),
                            });
                        }
                        monpaydtl.paydata = payval;
                        monpaydtl.status = "111";
                        monpaydtl.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (monpaydtl.status == "111")
            {

                Context.Response.Write(js.Serialize(monpaydtl));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }


        public class gross_amt_class
        {
            public string gross_total { get; set; }

            public string tot_deduction { get; set; }

            public string pay_month { get; set; }

            public string status { get; set; }

            public string result { get; set; }

        }

        [WebMethod]
        public void getGwossAmt(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            gross_amt_class grsval = new gross_amt_class();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("4", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {

                        grsval.gross_total = dt.Rows[0][0].ToString();
                        grsval.tot_deduction = dt.Rows[0][1].ToString();
                        grsval.pay_month = dt.Rows[0][2].ToString();
                        grsval.status = "111";
                        grsval.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (grsval.status == "111")
            {

                Context.Response.Write(js.Serialize(grsval));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }


        public class basicdtl_class
        {
            public string emp_code { get; set; }

            public string emp_name { get; set; }

            public string join_dt { get; set; }

            public string post_name { get; set; }

            public string dep_name { get; set; }

            public string branch_id { get; set; }

            public string branch_name { get; set; }

            public string emp_email { get; set; }

            public string cont_phone { get; set; }

            public string designation { get; set; }

            public string birth_date { get; set; }

            public string uan_no { get; set; }

            public string no_of_lop { get; set; }

            public string no_of_working_days { get; set; }

            public string gender { get; set; }

            public string pan_no { get; set; }

            public string esi_no { get; set; }

            public string status { get; set; }

            public string result { get; set; }
        }


        [WebMethod]
        public void getHrm_basicdata(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            basicdtl_class grsval = new basicdtl_class();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("1", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {

                        grsval.emp_code = dt.Rows[0][0].ToString();
                        grsval.emp_name = dt.Rows[0][1].ToString();
                        grsval.join_dt = dt.Rows[0][2].ToString();
                        grsval.post_name = dt.Rows[0][3].ToString();
                        grsval.dep_name = dt.Rows[0][4].ToString();
                        grsval.branch_id = dt.Rows[0][5].ToString();
                        grsval.branch_name = dt.Rows[0][6].ToString();
                        grsval.emp_email = dt.Rows[0][7].ToString();
                        grsval.cont_phone = dt.Rows[0][8].ToString();
                        grsval.designation = dt.Rows[0][9].ToString();
                        grsval.birth_date = dt.Rows[0][10].ToString();
                        grsval.uan_no = dt.Rows[0][11].ToString();
                        grsval.no_of_lop = dt.Rows[0][12].ToString();
                        grsval.no_of_working_days = dt.Rows[0][13].ToString();
                        grsval.gender = dt.Rows[0][14].ToString();
                        grsval.pan_no = dt.Rows[0][15].ToString();
                        grsval.esi_no = dt.Rows[0][16].ToString();
                        grsval.status = "111";
                        grsval.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (grsval.status == "111")
            {

                Context.Response.Write(js.Serialize(grsval));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }




        public class salarycomt
        {
            public string earnings { get; set; }

            public string monthly_rate { get; set; }

            public string current_month { get; set; }

            public string arrears { get; set; }
            public string total { get; set; }

        }
        public class salarycomtlist
        {
            public List<salarycomt> paydata { get; set; }
            public string status { get; set; }

            public string result { get; set; }

        }



        [WebMethod]
        public void getSalaryComnt(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            salarycomtlist monpaydtl = new salarycomtlist();
            List<salarycomt> newpayval = new List<salarycomt>();
            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("2", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            newpayval.Add(new salarycomt()
                            {
                                earnings = dr[0].ToString(),
                                monthly_rate = dr[1].ToString(),
                                current_month = dr[2].ToString(),
                                arrears = dr[3].ToString(),
                                total = dr[4].ToString(),

                            });
                        }
                        monpaydtl.paydata = newpayval;
                        monpaydtl.status = "111";
                        monpaydtl.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (monpaydtl.status == "111")
            {

                Context.Response.Write(js.Serialize(monpaydtl));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        public class deductcomt
        {
            public string deductions { get; set; }

            public string current_month_ded { get; set; }



        }
        public class deductcomtlist
        {
            public List<deductcomt> paydata { get; set; }
            public string status { get; set; }

            public string result { get; set; }

        }




        [WebMethod]
        public void getDeductnComnt(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            deductcomtlist monpaydtl = new deductcomtlist();
            List<deductcomt> newpayval = new List<deductcomt>();
            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("3", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                        {
                            newpayval.Add(new deductcomt()
                            {
                                deductions = dr[0].ToString(),
                                current_month_ded = dr[1].ToString(),


                            });
                        }
                        monpaydtl.paydata = newpayval;
                        monpaydtl.status = "111";
                        monpaydtl.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (monpaydtl.status == "111")
            {

                Context.Response.Write(js.Serialize(monpaydtl));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }


        public class net_pay_class
        {
            public string netpay_amt { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        public class esi_class
        {
            public string employer_pf { get; set; }

            public string employer_esi { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        [WebMethod]
        public void getNetpayAmt(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            net_pay_class grsval = new net_pay_class();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("5", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {

                        grsval.netpay_amt = dt.Rows[0][0].ToString();


                        grsval.status = "111";
                        grsval.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (grsval.status == "111")
            {

                Context.Response.Write(js.Serialize(grsval));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        [WebMethod]
        public void getEsiAmt(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            esi_class grsval = new esi_class();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("6", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {

                        grsval.employer_pf = dt.Rows[0][0].ToString();
                        grsval.employer_esi = dt.Rows[0][1].ToString();


                        grsval.status = "111";
                        grsval.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (grsval.status == "111")
            {

                Context.Response.Write(js.Serialize(grsval));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }




        public class bank_class
        {
            public string Payment_Type { get; set; }

            public string bank_account { get; set; }

            public string bank_name { get; set; }

            public string ifsc_code { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }



        [WebMethod]
        public void getBank_dtls(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            bank_class grsval = new bank_class();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("7", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {

                        grsval.Payment_Type = dt.Rows[0][0].ToString();
                        grsval.bank_account = dt.Rows[0][1].ToString();
                        grsval.bank_name = dt.Rows[0][2].ToString();
                        grsval.ifsc_code = dt.Rows[0][3].ToString();


                        grsval.status = "111";
                        grsval.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (grsval.status == "111")
            {

                Context.Response.Write(js.Serialize(grsval));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }

        public class lop_class
        {
            public string LEAVE_DURATION { get; set; }

            public string LEAVE_DAYS { get; set; }

        }
        public class lop_list
        {

            public List<lop_class> lopdata { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        [WebMethod]
        public void getLopDuration(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            lop_list grsval = new lop_list();
            List<lop_class> lopdt = new List<lop_class>();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("10", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {


                        foreach (DataRow dr in dt.Rows)
                        {
                            lopdt.Add(new lop_class()
                            {
                                LEAVE_DURATION = dr[0].ToString(),
                                LEAVE_DAYS = dr[1].ToString(),


                            });
                        }
                        grsval.lopdata = lopdt;

                        grsval.status = "111";
                        grsval.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (grsval.status == "111")
            {

                Context.Response.Write(js.Serialize(grsval));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        [WebMethod]
        public void checkSalarySlipBlock(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('~');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_hRfunction("11", dataArray[1], dataArray[2]);
                    if (dt.Rows.Count > 0)
                    {
                        stateNotes.status = "111";
                        stateNotes.result = dt.Rows[0][0].ToString(); ;
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No block found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }




            Context.Response.Write(js.Serialize(stateNotes));

        }


        public class menuaccess_class
        {
            public string menu_id { get; set; }

            public string menu_name { get; set; }

        }
        public class menuaccess_list
        {

            public List<menuaccess_class> lopdata { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }

        [WebMethod]
        public void get_ess_menu_tree(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            menuaccess_list grsval = new menuaccess_list();
            List<menuaccess_class> lopdt = new List<menuaccess_class>();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('$');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_ess_virtual_access("1", dataArray[1]);
                    if (dt.Rows.Count > 0)
                    {


                        foreach (DataRow dr in dt.Rows)
                        {
                            lopdt.Add(new menuaccess_class()
                            {
                                menu_id = dr[0].ToString(),
                                menu_name = dr[1].ToString(),


                            });
                        }
                        grsval.lopdata = lopdt;

                        grsval.status = "111";
                        grsval.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (grsval.status == "111")
            {

                Context.Response.Write(js.Serialize(grsval));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }





        [WebMethod]
        public void virtual_office_menu_add(string name, string post_id, string dept_id, string empcode, string branch_id, string main_menu, string sessionId)
        {
            RValue stateNotes = new RValue();


            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    if (String.IsNullOrEmpty(main_menu) == false)
                    {

                        string indata = name + "~" + post_id + "~" + dept_id + "~" + empcode + "~" + branch_id + "~" + main_menu;

                        dt = db.get_ess_virtual_access("2", indata);
                        if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() == "111"))
                        {
                            stateNotes.result = "Successfully Completed...";
                            stateNotes.status = "111";
                        }
                        else
                        {
                            stateNotes.result = "Error...";
                            stateNotes.status = "222";
                        }

                    }
                    else
                    {
                        stateNotes.result = "main Menu cannot empty";
                        stateNotes.status = "333";
                    }

                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));
        }


        [WebMethod]
        public void virtual_office_menu_delete(string menu_id, string menu_name, string main_menu_id, string new_status_id, string sessionId)
        {
            RValue stateNotes = new RValue();


            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    if (String.IsNullOrEmpty(main_menu_id) == false)
                    {

                        string indata = menu_id + "~" + menu_name + "~" + main_menu_id + "~" + new_status_id;

                        dt = db.get_ess_virtual_access("3", indata);
                        if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() == "111"))
                        {
                            stateNotes.result = "Successfully Completed...";
                            stateNotes.status = "111";
                        }
                        else
                        {
                            stateNotes.result = "Error...";
                            stateNotes.status = "222";
                        }

                    }
                    else
                    {
                        stateNotes.result = "SubMenu cannot empty";
                        stateNotes.status = "333";
                    }

                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));
        }


        [WebMethod]
        public void virtual_office_menu_access_update(string menu_id, string menu_name, string main_menu_id, string new_menu_name, string new_post_id, string new_dept_id, string new_empcode, string new_branch_id, string sessionId)
        {
            RValue stateNotes = new RValue();


            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            try
            {
                if (isSessionValid(sessionId) == "1")
                {

                    if (String.IsNullOrEmpty(main_menu_id) == false)
                    {

                        string indata = menu_id + "~" + menu_name + "~" + main_menu_id + "~" + new_menu_name + "~" + new_post_id + "~" + new_dept_id + "~" + new_empcode + "~" + new_branch_id;

                        dt = db.get_ess_virtual_access("4", indata);
                        if ((dt.Rows.Count > 0) && (dt.Rows[0][0].ToString() == "111"))
                        {
                            stateNotes.result = "Successfully Completed...";
                            stateNotes.status = "111";
                        }
                        else
                        {
                            stateNotes.result = "Error...";
                            stateNotes.status = "222";
                        }

                    }
                    else
                    {
                        stateNotes.result = "Main Menu cannot empty";
                        stateNotes.status = "333";
                    }

                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.result = "Exception : " + ex.Message;
                stateNotes.status = "666";
            }

            Context.Response.Write(js.Serialize(stateNotes));
        }



        public class ba_quatation
        {
            public string marketing_actyid { get; set; }

            public string activity { get; set; }

            public string bacode { get; set; }
            public string qtn_dt { get; set; }
            public string negot_amt { get; set; }
            public string qutnid { get; set; }

        }
        public class ba_quatation_list
        {

            public List<ba_quatation> lopdata { get; set; }
            public string status { get; set; }

            public string result { get; set; }
        }


        [WebMethod]
        public void get_ba_quotation_list(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            ba_quatation_list grsval = new ba_quatation_list();
            List<ba_quatation> lopdt = new List<ba_quatation>();

            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('$');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_ba_new_method("32", dataArray[1]);
                    if (dt.Rows.Count > 0)
                    {


                        foreach (DataRow dr in dt.Rows)
                        {
                            lopdt.Add(new ba_quatation()
                            {
                                marketing_actyid = dr[0].ToString(),
                                activity = dr[1].ToString(),
                                bacode = dr[2].ToString(),
                                qtn_dt = dr[3].ToString(),
                                negot_amt = dr[4].ToString(),
                                qutnid = dr[5].ToString(),


                            });
                        }
                        grsval.lopdata = lopdt;

                        grsval.status = "111";
                        grsval.result = "success";
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "No data found";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }


            if (grsval.status == "111")
            {

                Context.Response.Write(js.Serialize(grsval));
            }
            else
            {

                Context.Response.Write(js.Serialize(stateNotes));
            }
        }



        [WebMethod]
        public void get_ba_quotation_action(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";


            RValue stateNotes = new RValue();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('$');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_ba_new_method("34", dataArray[1]);
                    if (dt.Rows[0][0].ToString()== "111")
                    {
                        stateNotes.status = "111";
                        stateNotes.result = dt.Rows[0][1].ToString(); ;
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "Somthing went wrong";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process";
            }




            Context.Response.Write(js.Serialize(stateNotes));

        }


        public class image_hold
        {
            public string image { get; set; }
            public string status { get; set; }
            public string result { get; set; }
        }

        [WebMethod]
        public void get_ba_quotation_doc(string Indata)
        {
            Context.Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Context.Response.Cache.SetNoStore();
            Context.Response.Clear();
            Context.Response.ContentType = "application/json";
            byte[] s;

            RValue stateNotes = new RValue();
            image_hold val = new image_hold();

            try
            {
                string decryptedData = Decrypt(Indata);
                string[] dataArray = decryptedData.Split('$');

                if (isSessionValid(dataArray[0]) == "1")
                {

                    dt = db.get_ba_new_method("35", dataArray[1]);
                    if (dt.Rows[0][0].ToString() == "111")
                    {
                        s = (byte[])dt.Rows[0][1];
                        string str = Convert.ToBase64String(s);
                        if (!str.Equals(null))
                        {
                            val.image = str;
                            val.status = "111";
                            val.result = "Success";
                        }
                        else
                        {
                            stateNotes.status = "222";
                            stateNotes.result = "Somthing went wrong";
                        }
                    }
                    else
                    {
                        stateNotes.status = "222";
                        stateNotes.result = "Somthing went wrong";
                    }
                }
                else
                {
                    stateNotes.status = "555";
                    stateNotes.result = "Session Expired";
                }


            }
            catch (Exception ex)
            {
                stateNotes.status = "666";
                stateNotes.result = "Sorry..Unable to process"+ex;
            }



            if (val.status == "111")
            {
                Context.Response.Write(js.Serialize(val));
            }
            else { Context.Response.Write(js.Serialize(stateNotes)); }

        }


        private byte[] convertTiffToPdf(byte[] tiffImageByteArray)
        {
            PdfDocument doc = new PdfDocument();
            byte[] docBytes;
            //doc.PageSettings.Margins.All = 0;



            //Get the image stream and draw frame by frame
            using (var tiffMemoryStream = new MemoryStream(tiffImageByteArray))
            using (var tiffImage = new PdfBitmap(System.Drawing.Image.FromStream(tiffMemoryStream)))
            {
                int frameCount = tiffImage.FrameCount;
                for (int i = 0; i < frameCount; i++)
                {
                    //Add pages to the document
                    var page = doc.Pages.Add();
                    //Getting page size to fit the image within the page
                    SizeF pageSize = page.GetClientSize();
                    //Selecting frame in TIFF
                    tiffImage.ActiveFrame = i;
                    //Draw TIFF frame
                    page.Graphics.DrawImage(tiffImage, 0, 0, pageSize.Width, pageSize.Height);
                }



                //Creates a new Memory stream
                MemoryStream stream = new MemoryStream();
                // Saves the document as stream
                doc.Save(stream);
                doc.Close(true);
                // Converts the PdfDocument object to byte form.
                docBytes = stream.ToArray();
                var docMemoryStream = new MemoryStream(docBytes);



            }



            return docBytes;
        }


    }
}
