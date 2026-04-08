<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="dashboard.aspx.cs" Inherits="HotelBooking.dashboard_page" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Dashboard - HotelBooking</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1 class="text-3xl font-bold mb-8">Dashboard</h1>

    <!-- USER DASHBOARD -->
    <asp:Panel ID="PN_User" runat="server" Visible="false">

    <div class="grid md:grid-cols-2 gap-6">

    <a href="dashboard/edit-profile.aspx"
    class="bg-white/10 p-6 rounded-xl border border-white/10 hover:scale-105 transition">
    <h2 class="text-xl font-semibold mb-2">Edit Profile</h2>
    <p class="text-neutral-300">Update your account information</p>
    </a>

    <a href="bookings.aspx"
    class="bg-white/10 p-6 rounded-xl border border-white/10 hover:scale-105 transition">
    <h2 class="text-xl font-semibold mb-2">View Bookings</h2>
    <p class="text-neutral-300">See your hotel reservations</p>
    </a>

    </div>

    </asp:Panel>


    <!-- MANAGER DASHBOARD -->
    <asp:Panel ID="PN_Manager" runat="server" Visible="false">

    <div class="grid md:grid-cols-2 gap-6">

        <a href="dashboard/edit-profile.aspx"
        class="bg-white/10 p-6 rounded-xl border border-white/10 hover:scale-105 transition">
        <h2 class="text-xl font-semibold mb-2">Edit Profile</h2>
        <p class="text-neutral-300">Update your account information</p>
        </a>

        <a href="bookings.aspx"
        class="bg-white/10 p-6 rounded-xl border border-white/10 hover:scale-105 transition">
        <h2 class="text-xl font-semibold mb-2">View Bookings</h2>
        <p class="text-neutral-300">See your hotel reservations</p>
        </a>

    </div>

    <h2 class="text-2xl font-semibold mb-6 mt-6">Your Hotels</h2>

    <asp:Repeater ID="RP_ManagerHotels" runat="server">

    <HeaderTemplate>
    <div class="grid md:grid-cols-3 gap-6">
    </HeaderTemplate>

    <ItemTemplate>

    <div class="bg-white/10 p-5 rounded-xl border border-white/10">

    <h3 class="text-lg font-semibold mb-2">
    <%# Eval("name") %>
    </h3>

    <p class="text-neutral-300 mb-4">
    <%# Eval("country") %>
    </p>

    <a href='/dashboard/edit-hotel.aspx?id=<%# Eval("id") %>'
    class="px-4 py-2 bg-white/20 rounded-lg hover:border-white border border-transparent">
    Edit Hotel
    </a>

    <a href='/dashboard/hotel-bookings.aspx?id=<%# Eval("id") %>'
       class="ml-2 px-4 py-2 bg-white/20 rounded-lg hover:border-white border border-transparent">
        View Bookings
    </a>

    </div>

    </ItemTemplate>

    <FooterTemplate>
    </div>
    </FooterTemplate>

    </asp:Repeater>

    </asp:Panel>


    <!-- ADMIN DASHBOARD -->
    <asp:Panel ID="PN_Admin" runat="server" Visible="false">

    <div class="grid md:grid-cols-2 gap-6">

        <a href="dashboard/edit-profile.aspx"
        class="bg-white/10 p-6 rounded-xl border border-white/10 hover:scale-105 transition">
        <h2 class="text-xl font-semibold mb-2">Edit Profile</h2>
        <p class="text-neutral-300">Update your account information</p>
        </a>

        <a href="bookings.aspx"
        class="bg-white/10 p-6 rounded-xl border border-white/10 hover:scale-105 transition">
        <h2 class="text-xl font-semibold mb-2">View Bookings</h2>
        <p class="text-neutral-300">See your hotel reservations</p>
        </a>

    </div>

    <div class="mb-6">

    <h2 class="mt-6 mb-6 text-2xl font-semibold">All Hotels</h2>

    <a href="/dashboard/create-hotel.aspx"
        class="px-4 py-2 bg-white/20 rounded-lg border border-transparent hover:border-white">
        Create Hotel
    </a>

    </div>

    <asp:Repeater ID="RP_AllHotels" runat="server">

    <HeaderTemplate>
    <div class="grid md:grid-cols-3 gap-6">
    </HeaderTemplate>

    <ItemTemplate>

    <div class="bg-white/10 p-5 rounded-xl border border-white/10">

    <h3 class="text-lg font-semibold mb-2">
    <%# Eval("name") %>
    </h3>

    <p class="text-neutral-300 mb-3">
    <%# Eval("country") %>
    </p>

    <a href='/dashboard/edit-hotel.aspx?id=<%# Eval("id") %>'
    class="px-4 py-2 bg-white/20 rounded-lg hover:border-white border border-transparent">
    Edit Hotel
    </a>

    </div>

    </ItemTemplate>

    <FooterTemplate>
    </div>
    </FooterTemplate>

    </asp:Repeater>


    <h2 class="text-2xl font-semibold mt-12 mb-6">Users</h2>

    <div class="flex gap-3 mb-4">

        <asp:TextBox ID="TB_SearchUser" runat="server"
            AutoPostBack="true"
            OnTextChanged="TB_SearchUser_TextChanged"
            placeholder="Search users..."
            CssClass="px-4 py-2 placeholder-zinc-300 rounded-lg bg-white/10 border border-white/20 w-full" />

    </div>

    <asp:Repeater ID="RP_Users" runat="server">

    <ItemTemplate>

    <div class='<%# Convert.ToInt32(Eval("type")) == 0 
        ? "flex justify-between items-center bg-red-500/20 border border-red-400/40 p-4 rounded-lg mb-2" 
        : "flex justify-between items-center bg-white/10 p-4 rounded-lg mb-2" %>'>

        <span>
            <%# Eval("id") %> - <%# Eval("name") %>
            <span class="text-neutral-300">(<%# Eval("email") %>)</span>
        </span>

        <asp:HiddenField ID="HF_UserId" runat="server" Value='<%# Eval("id") %>' />

        <div>

            <asp:LinkButton ID="BT_SwitchType" runat="server"
                OnClick="BT_SwitchType_Click"
                Visible='<%# Convert.ToInt32(Eval("type")) == 1 || Convert.ToInt32(Eval("type")) == 2 %>'
                CssClass="px-4 py-2 rounded-lg bg-white/20 backdrop-blur-sm border border-transparent hover:border-white hover:bg-white/30">
                <%# Convert.ToInt32(Eval("type")) == 1 ? "Switch to Manager" : "Switch to User" %>
            </asp:LinkButton>

            <asp:LinkButton ID="BT_BanUser" runat="server"
                OnClick="BT_BanUser_Click"
                Visible='<%# Convert.ToInt32(Eval("type")) == 1 %>'
                CssClass="px-4 py-2 rounded-lg bg-white/20 backdrop-blur-sm border border-transparent hover:border-red-500 hover:bg-red-500/30">
                <%# Convert.ToInt32(Eval("type")) == 0 ? "Unban" : "Ban" %>
            </asp:LinkButton>

        </div>

    </div>

    </ItemTemplate>

    </asp:Repeater>

    <div class="flex justify-center gap-4 mt-6">

        <asp:Button ID="BT_Prev" runat="server" Text="<"
            OnClick="BT_Prev_Click"
            CssClass="px-4 py-2 bg-white/20 rounded-lg hover:border-white border border-transparent hover:cursor-pointer" />

        <asp:Label ID="LB_Page" runat="server"
            CssClass="px-4 py-2" />

        <asp:Button ID="BT_Next" runat="server" Text=">"
            OnClick="BT_Next_Click"
            CssClass="px-4 py-2 bg-white/20 rounded-lg hover:border-white border border-transparent hover:cursor-pointer" />

    </div>

    </asp:Panel>
</asp:Content>
