<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="banned.aspx.cs" Inherits="HotelBooking.banned" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="flex items-center justify-center min-h-[74vh]">
        <div class="bg-white/10 backdrop-blur-md border-white/20 rounded-2xl shadow-xl p-10 text-center max-w-lg w-full animate-fade-in">
            <div class="text-red-400 text-6xl mb-6">
                🛇
            </div>

            <h1 class="text-3xl font-bold mb-4">
                Account Banned
            </h1>

            <p class="text-neutral-300 mb-6">
                Your account has been banned and you no longer have access to the platform. If you believe this is a mistake, please contact support
            </p>

            <div class="flex justify-center gap-4">
                <asp:HyperLink 
                    ID="HL_Home" 
                    runat="server" 
                    NavigateUrl="logout.aspx"
                    CssClass="px-6 py-3 rounded-lg bg-white/20 border border-transparent hover:border-white transition-all duration-300 hover:scale-105">
                    Logout
                </asp:HyperLink>
            </div>
        </div>
    </div>
</asp:Content>
