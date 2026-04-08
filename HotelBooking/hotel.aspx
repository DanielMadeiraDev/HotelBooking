<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="hotel.aspx.cs" Inherits="HotelBooking.hotel" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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

                <p class="text-yellow-400 mb-2 text-xl">
                    <asp:Label ID="LB_Stars" runat="server" CssClass="text-yellow-400 text-xl" />
                </p>

                <p class="text-neutral-300 mb-4">
                    <asp:Label ID="LB_Rating" runat="server" />
                </p>

                <p class="text-white mb-4">
                    <asp:Label ID="LB_Price" runat="server" />
                </p>

                <div class="mt-8">

                    <h2 class="text-xl font-semibold mb-4">
                        Book this hotel
                    </h2>

                    <div class="grid md:grid-cols-3 gap-4">

                        <div class="flex flex-col">
                            <label class="text-sm text-neutral-300 mb-1">Check-In</label>
                            <asp:TextBox ID="TB_CheckIn" runat="server" TextMode="Date"
                                CssClass="bg-white/20 border border-white/20 rounded-lg p-3 text-white focus:outline-none focus:ring-2 focus:ring-white"/>
                        </div>

                        <div class="flex flex-col">
                            <label class="text-sm text-neutral-300 mb-1">Check-Out</label>
                            <asp:TextBox ID="TB_CheckOut" runat="server" TextMode="Date"
                                CssClass="bg-white/20 border border-white/20 rounded-lg p-3 text-white focus:outline-none focus:ring-2 focus:ring-white"/>
                        </div>

                        <div class="flex flex-col">
                            <label class="text-sm text-neutral-300 mb-1">Room Type</label>
                            <asp:DropDownList ID="DDL_RoomType" runat="server"
                                CssClass="bg-white/20 border border-white/20 rounded-lg p-3 text-white">
                                <asp:ListItem Value="single">Single</asp:ListItem>
                                <asp:ListItem Value="double">Double</asp:ListItem>
                                <asp:ListItem Value="suite">Suite</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                    </div>

                    <asp:Button
                        ID="BT_Book"
                        runat="server"
                        Text="Book Now"
                        OnClick="BT_Book_Click"
                        CssClass="mt-6 px-6 py-3 rounded-lg bg-white/20 border border-transparent hover:border-white transition-all duration-300 hover:scale-105 cursor-pointer"
                    />

                    <asp:Label ID="LB_BookingMessage" runat="server"></asp:Label>

                    <asp:Panel ID="ReviewForm" runat="server">

                        <h2 class="text-2xl font-bold mt-10 mb-4">Leave a Review</h2>

                        <asp:DropDownList ID="DDL_Rating" runat="server"
                            CssClass="bg-white/10 border border-white/20 rounded p-2 text-white">
                            <asp:ListItem Value="5">★★★★★ (5)</asp:ListItem>
                            <asp:ListItem Value="4">★★★★☆ (4)</asp:ListItem>
                            <asp:ListItem Value="3">★★★☆☆ (3)</asp:ListItem>
                            <asp:ListItem Value="2">★★☆☆☆ (2)</asp:ListItem>
                            <asp:ListItem Value="1">★☆☆☆☆ (1)</asp:ListItem>
                        </asp:DropDownList>

                        <br /><br />

                        <asp:TextBox ID="TB_Review" runat="server"
                            TextMode="MultiLine"
                            Rows="4"
                            CssClass="w-full bg-white/20 border border-white/20 rounded-lg p-3 text-white placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white"
                            placeholder="Write your review...">
                        </asp:TextBox>

                        <br /><br />

                        <asp:Button ID="BT_SubmitRating" runat="server"
                            Text="Submit Review"
                            OnClick="BT_SubmitRating_Click"
                            CssClass="px-8 py-4 bg-white/20 rounded-lg hover:border-white border border-transparent hover:scale-105 transition cursor-pointer" />

                    </asp:Panel>

                    <h2 class="text-2xl font-bold mt-10 mb-4">Reviews</h2>

                    <asp:Repeater ID="RP_Ratings" runat="server">
                        <ItemTemplate>
                            <div class="bg-white/5 border border-white/10 rounded p-4 mb-4">
            
                                <div class="flex justify-between items-center mb-2">
                                    <span class="font-bold"><%# Eval("name") %></span>
                                    <span class="text-yellow-400">
                                        <%# new string('★', Convert.ToInt32(Eval("rating"))) %>
                                    </span>
                                </div>

                                <p class="text-neutral-300">
                                    <%# Eval("content") %>
                                </p>

                            </div>
                        </ItemTemplate>
                    </asp:Repeater>

                </div>

            </div>

        </div>

    </div>
</asp:Content>
