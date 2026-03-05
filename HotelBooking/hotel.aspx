<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="hotel.aspx.cs" Inherits="HotelBooking.hotel" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>TODO</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="max-w-5xl mx-auto">

        <div class="bg-white/10 backdrop-blur-md border border-white/20 rounded-2xl shadow-xl overflow-hidden">

            <asp:Image ID="IMG_Hotel" runat="server" CssClass="w-full h-80 object-cover" />

            <div class="p-8">

                <h1 class="text-3xl font-bold mb-3">
                    <asp:Label ID="LB_Name" runat="server" />
                </h1>

                <p class="text-neutral-300 mb-2">
                    <asp:Label ID="LB_Country" runat="server" />
                </p>

                <p class="text-yellow-400 mb-6 text-xl">
                    <asp:Label ID="LB_Stars" runat="server" CssClass="text-yellow-400 text-xl" />
                </p>

                <div class="mt-8">

                    <h2 class="text-xl font-semibold mb-4">
                        Book this hotel
                    </h2>

                    <div class="grid md:grid-cols-3 gap-4">

                        <div class="flex flex-col">
                            <label class="text-sm text-neutral-300 mb-1">Check-In</label>
                            <asp:TextBox ID="TB_CheckIn" runat="server" TextMode="Date"
                                CssClass="bg-white/20 border border-white/20 rounded-lg p-3"/>
                        </div>

                        <div class="flex flex-col">
                            <label class="text-sm text-neutral-300 mb-1">Check-Out</label>
                            <asp:TextBox ID="TB_CheckOut" runat="server" TextMode="Date"
                                CssClass="bg-white/20 border border-white/20 rounded-lg p-3"/>
                        </div>

                        <div class="flex flex-col">
                            <label class="text-sm text-neutral-300 mb-1">Guests</label>
                            <asp:TextBox ID="TB_Guests" runat="server"
                                CssClass="bg-white/20 border border-white/20 rounded-lg p-3"/>
                        </div>

                    </div>

                    <asp:Button
                        ID="BT_Book"
                        runat="server"
                        Text="Book Now"
                        CssClass="mt-6 px-6 py-3 rounded-lg bg-white/20 border border-transparent hover:border-white transition-all duration-300 hover:scale-105 cursor-pointer"
                    />

                </div>

            </div>

        </div>

    </div>
</asp:Content>
