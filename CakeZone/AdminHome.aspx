<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="AdminHome.aspx.cs" Inherits="CakeZone.AdminHome" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        
        
        .auto-style3 {
            width: 40px;
            height: 29px;
        }
        .auto-style4 {
            width: 95px;
        }
        .auto-style5 {
            height: 10px;
        }
        .auto-style7 {
            height: 73px;
        }
        .auto-style8 {
            width: 40px;
            height: 73px;
        }
        .auto-style9 {
            width: 95px;
            height: 73px;
        }
        .auto-style10 {
            height: 8px;
        }
        
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
                <tr>
                    <td class="auto-style30"></td>
                    <td class="auto-style31"></td>
                    <td class="auto-style30"></td>
                    <td class="auto-style32"></td>
                    <td class="auto-style30"></td>
                </tr>
                <tr>
                    <td class="auto-style30"></td>
                    <td class="auto-style31"></td>
                    <td class="auto-style30">Add more Categories</td>
                    <td class="auto-style32"></td>
                    <td class="auto-style30">Edit Categories here</td>
                </tr>
                <tr>
                    <td class="auto-style27"></td>
                    <td class="auto-style28"></td>
                    <td class="auto-style27">
                        <asp:ImageButton ID="ImageButton2" runat="server" Height="121px" ImageUrl="~/Photos/AddCat_Icon.jpg" Width="136px" OnClick="ImageButton2_Click" />
                    </td>
                    <td class="auto-style29"></td>
                    <td class="auto-style27">
                        <asp:ImageButton ID="ImageButton4" runat="server" Height="107px" ImageUrl="~/Photos/EditCat_Icon.jpg" Width="110px" OnClick="ImageButton4_Click" />
                    </td>
                </tr>
                <tr>
                    <td class="auto-style7"></td>
                    <td class="auto-style8"></td>
                    <td class="auto-style7"></td>
                    <td class="auto-style9"></td>
                    <td class="auto-style7"></td>
                </tr>
                <tr>
                    <td class="auto-style3"></td>
                    <td class="auto-style19"></td>
                    <td class="auto-style19">Add More Products here</td>
                    <td class="auto-style20"></td>
                    <td class="auto-style3">Edit Products here</td>
                </tr>
                    <tr>
                    <td class="auto-style33"></td>
                    <td class="auto-style34"></td>
                    <td class="auto-style33">
                        <asp:ImageButton ID="ImageButton1" runat="server" Height="169px" ImageUrl="~/Photos/AddPro_Icon.jpg" Width="185px" OnClick="ImageButton1_Click" />
                    </td>
                    <td class="auto-style35"></td>
                    <td class="auto-style33">
                        <asp:ImageButton ID="ImageButton3" runat="server" Height="188px" ImageUrl="~/Photos/EditPro_Icon.jpg" Width="202px" OnClick="ImageButton3_Click" />
                        </td>
                </tr>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style5">&nbsp;</td>
                    <td class="auto-style4">&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style5">&nbsp;</td>
                    <td class="auto-style4">&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style10"></td>
                    <td class="auto-style11"></td>
                    <td class="auto-style10">
                        <asp:LinkButton ID="LinkButton1" runat="server" OnClick="LinkButton1_Click">View User FeedBacks</asp:LinkButton>
&nbsp;</td>
                    <td class="auto-style12"></td>
                    <td class="auto-style10"></td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style5">&nbsp;</td>
                    <td class="auto-style4">&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
</asp:Content>
