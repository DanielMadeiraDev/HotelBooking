<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="search.aspx.cs" Inherits="HotelBooking.search" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>Search - HotelBooking</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h1 class="text-3xl font-bold mb-6">Search Results</h1>

    <asp:Label ID="LB_Info" runat="server" CssClass="text-neutral-300 mb-4 block" />

    <asp:Repeater ID="RP_Results" runat="server">

    <HeaderTemplate>
    <div class="grid md:grid-cols-3 gap-6">
    </HeaderTemplate>

    <ItemTemplate>

    <div class="bg-white/10 backdrop-blur-md rounded-2xl shadow-lg border border-white/20 
                overflow-hidden transform transition-all duration-300 
                hover:scale-105 hover:shadow-2xl">

        <img src='<%# Eval("imagePath") %>' 
             class="w-full h-48 object-cover" />

        <div class="p-6">
            <h4 class="text-xl font-semibold mb-2 text-white">
                <%# Eval("name") %>
            </h4>

            <p class="text-neutral-300 mb-2">
                <%# Eval("country") %>
            </p>

            <p class="text-yellow-400 mb-2">
                <%# new string('★', Convert.ToInt32(Eval("stars"))) %>
            </p>

            <p class="text-neutral-300 mb-4">
                Rating - <%# Eval("rating") %>
            </p>

            <p class="text-neutral-300 mb-2">
                From <%# Convert.ToDecimal(Eval("singlePrice")).ToString("F2") %>€ / night
            </p>

            <p class="text-white mb-2">
                Total: €<%# Convert.ToDecimal(Eval("totalPrice")).ToString("F2") %>
            </p>

            <asp:Button ID="BT_View" runat="server"
                Text="View More"
                CommandArgument='<%# Eval("id") %>'
                CssClass="px-4 py-2 rounded-lg bg-white/20 backdrop-blur-sm 
                          text-white border border-transparent 
                          hover:border-white transition-all duration-300 cursor-pointer"
                OnCommand="BT_View_Command" />
        </div>

    </ItemTemplate>

    <FooterTemplate>
    </div>
    </FooterTemplate>

    </asp:Repeater>
</asp:Content>
