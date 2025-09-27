<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CakeZone.Login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
    .auto-style1 {
        width: 100%;
        height: 664px;
    }
    .auto-style2 {
            height: 66px;
            width: 416px;
        }
    .auto-style3 {
        width: 440px;
    }
        .auto-style4 {
            width: 879px;
            height: 17px;
        }
        .auto-style7 {
            width: 440px;
            height: 22px;
        }
        .auto-style8 {
            height: 22px;
        }
        .auto-style9 {
            height: 22px;
            width: 416px;
        }
        .auto-style10 {
            width: 440px;
            height: 41px;
        }
        .auto-style11 {
            height: 41px;
        }
        .auto-style12 {
            height: 41px;
            width: 416px;
        }
        .auto-style13 {
            height: 21px;
        }
        .auto-style14 {
            height: 21px;
            width: 416px;
        }
        .auto-style15 {
            width: 440px;
            height: 21px;
        }
        .auto-style16 {
            height: 17px;
            width: 416px;
        }
        .auto-style17 {
            height: 17px;
        }
        .auto-style21 {
        height: 24px;
    }
        .auto-style22 {
            height: 24px;
            width: 416px;
        }
        .auto-style23 {
            width: 440px;
            height: 24px;
        }
        .auto-style28 {
            width: 416px;
        }
        .auto-style29 {
            height: 21px;
            width: 879px;
        }
        .auto-style30 {
            width: 879px;
        }
        .auto-style31 {
            height: 24px;
            width: 879px;
        }
        .auto-style32 {
            height: 22px;
            width: 879px;
        }
        .auto-style33 {
            height: 41px;
            width: 879px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <table class="auto-style1">
        <tr>
                    <td class="auto-style29"></td>
                    <td class="auto-style14"></td>
                    <td class="auto-style15"></td>
                    <td class="auto-style13"></td>
                    <td class="auto-style13"></td>
                </tr>
        <tr>
                    <td class="auto-style29"></td>
                    <td class="auto-style14"></td>
                    <td class="auto-style15"></td>
                    <td class="auto-style13"></td>
                    <td class="auto-style13"></td>
                </tr>
                <tr>
                    <td class="auto-style30">&nbsp;</td>
                    <td align="center" colspan="2">!.............Login Here............!</td>
                    <td>
                        &nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style31"></td>
                    <td class="auto-style22"></td>
                    <td class="auto-style23"></td>
                    <td class="auto-style21"></td>
                    <td class="auto-style21"></td>
                </tr>
                <tr>
                    <td class="auto-style30"></td>
                    <td class="auto-style28">Username</td>
                    <td class="auto-style3">
                        <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                    &nbsp;&nbsp;
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextBox1" ErrorMessage="*Please enter your Username"></asp:RequiredFieldValidator>
                    </td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td class="auto-style29"></td>
                    <td class="auto-style14"></td>
                    <td class="auto-style15"></td>
                    <td class="auto-style13"></td>
                    <td class="auto-style13"></td>
                </tr>
                <tr>
                    <td class="auto-style4"></td>
                    <td class="auto-style16">Password</td>
                    <td class="auto-style17">
                        <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                    &nbsp;&nbsp;
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox2" ErrorMessage="*Please enter your Password "></asp:RequiredFieldValidator>
                    </td>
                    <td class="auto-style4"></td>
                    <td class="auto-style4"></td>
                </tr>
                <tr>
                    <td class="auto-style32"></td>
                    <td class="auto-style9"></td>
                    <td class="auto-style7"></td>
                    <td class="auto-style8"></td>
                    <td class="auto-style8"></td>
                </tr>
                <tr>
                    <td class="auto-style33"></td>
                    <td class="auto-style12"></td>
                    <td class="auto-style10">
                        <asp:Button ID="Button1" runat="server" Text="Login" OnClick="Button1_Click" style="height: 29px" />
                    &nbsp;&nbsp;
                        <asp:Label ID="Label1" runat="server" Text="Label" Visible="false"></asp:Label>
                    </td>
                    <td class="auto-style11"></td>
                    <td class="auto-style11"></td>
                </tr>
                <tr>
                    <td class="auto-style30">&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style30">&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">
                    &nbsp;&nbsp;
                        </td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style30">&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style30">&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style30">&nbsp;</td>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">&nbsp;</td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
</asp:Content>
