<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="hotel-bookings.aspx.cs" Inherits="HotelBooking.dashboard.hotel_bookings" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1 class="text-3xl font-bold mb-8">Hotel Bookings</h1>

    <asp:Repeater ID="RP_HotelBookings" runat="server">

    <HeaderTemplate>
    <div class="grid md:grid-cols-2 lg:grid-cols-3 gap-6">
    </HeaderTemplate>

    <ItemTemplate>

    <div class="bg-white/10 p-5 rounded-xl border border-white/10">

        <h2 class="text-lg font-semibold mb-2">
            <%# Eval("userName") %>
        </h2>

        <p class="text-neutral-300 text-sm">
            Room: <%# Eval("roomType") %>
        </p>

        <p class="text-neutral-300 text-sm">
            Check-in: <%# Convert.ToDateTime(Eval("checkIn")).ToString("dd MMM yyyy") %>
        </p>

        <p class="text-neutral-300 text-sm">
            Check-out: <%# Convert.ToDateTime(Eval("checkOut")).ToString("dd MMM yyyy") %>
        </p>

        <p class="text-green-400 mt-2">
            € <%# Convert.ToDecimal(Eval("price")).ToString("F2") %>
        </p>

        <asp:HiddenField ID="HF_BookingId" runat="server" Value='<%# Eval("id") %>' />
        <asp:HiddenField ID="HF_RoomType" runat="server" Value='<%# Eval("roomType") %>' />

        <asp:LinkButton ID="BT_Delete" runat="server"
            OnClick="BT_Delete_Click"
            CssClass="mt-3 inline-block px-4 py-2 bg-red-500/30 border border-red-500 rounded-lg hover:bg-red-500/50">
            Delete Booking
        </asp:LinkButton>

    </div>

    </ItemTemplate>

    <FooterTemplate>
    </div>
    </FooterTemplate>

    </asp:Repeater>
</asp:Content>
