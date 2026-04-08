<%@ Page Title="" Language="C#" MasterPageFile="~/MainMasterpage.Master" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="HotelBooking.index" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <title>HotelBooking</title>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <section class="text-center py-16">
        <h2 class="text-4xl md:text-5xl font-bold mb-4">
            Find your perfect stay
        </h2>

        <p class="text-neutral-300 mb-10">
            Book hotels at the best prices worldwide
        </p>

        <div class="max-w-5xl mx-auto bg-white/10 backdrop-blur-md border border-white/20 rounded-2xl p-8 shadow-xl">
            <div class="grid grid-cols-1 md:grid-cols-4 gap-6">

                <div class="flex flex-col text-left">
                    <label class="mb-2 text-sm text-neutral-300">Country</label>
                    <asp:TextBox ID="TB_Country" runat="server" placeholder="Portugal"
                        CssClass="bg-white/20 border border-white/20 rounded-lg p-3 text-white 
                                  placeholder-neutral-300 focus:outline-none focus:ring-2 focus:ring-white" />
                </div>

                <div class="flex flex-col text-left">
                    <label class="mb-2 text-sm text-neutral-300">Check-In</label>
                    <asp:TextBox ID="TB_CheckIn" runat="server" TextMode="Date"
                        CssClass="bg-white/20 border border-white/20 rounded-lg p-3 text-white 
                                  focus:outline-none focus:ring-2 focus:ring-white" />
                </div>

                <div class="flex flex-col text-left">
                    <label class="mb-2 text-sm text-neutral-300">Check-Out</label>
                    <asp:TextBox ID="TB_CheckOut" runat="server" TextMode="Date"
                        CssClass="bg-white/20 border border-white/20 rounded-lg p-3 text-white 
                                  focus:outline-none focus:ring-2 focus:ring-white" />
                </div>

                <div class="flex items-end">
                    <asp:Button ID="BT_Search" runat="server" Text="Search"
                        CssClass="w-full px-4 py-3 rounded-lg bg-white/20 backdrop-blur-sm 
                                  text-white border-2 border-transparent 
                                  hover:border-white hover:scale-105 transition-all duration-300 cursor-pointer"
                        OnClick="BT_Search_Click" />
                </div>

            </div>
        </div>
    </section>

    <section class="py-16">
        <h3 class="text-3xl font-bold text-center mb-12">
            Featured Hotels
        </h3>

        <asp:Repeater ID="RP_Hotels" runat="server">
            <HeaderTemplate>
                <div class="grid gap-8 md:grid-cols-2 lg:grid-cols-3">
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
                            Rating - <%# Convert.ToDecimal(Eval("rating")) == 0 
                                ? "No Ratings Yet" 
                                : String.Format("{0:0.0}", Eval("rating")) %>
                        </p>

                        <p class="text-white mb-2">
                            From: <%# Convert.ToDecimal(Eval("singlePrice")).ToString("F2") %>€/night
                        </p>

                        <asp:Button ID="BT_View" runat="server"
                            Text="View More"
                            CommandArgument='<%# Eval("id") %>'
                            CssClass="px-4 py-2 rounded-lg bg-white/20 backdrop-blur-sm 
                                      text-white border border-transparent 
                                      hover:border-white transition-all duration-300 cursor-pointer"
                            OnCommand="BT_View_Command" />
                    </div>
                </div>
            </ItemTemplate>

            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>
    </section>
</asp:Content>
