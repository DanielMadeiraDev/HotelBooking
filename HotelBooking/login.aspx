<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="HotelBooking.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - HotelBooking</title>
    <script src="https://cdn.tailwindcss.com"></script>
    <link rel="stylesheet" href="/Public/CSS/global.css" />
</head>
<body class="min-h-screen bg-black bg-[url('/Images/Backgrounds/Sunset.jpg')] bg-cover bg-center flex items-center justify-center p-4 relative overflow-hidden">

    <form id="form1" runat="server" class="w-full flex items-center justify-center">

        <div class="bg-black/20 rounded-2xl shadow-2xl backdrop-blur-2xl w-full max-w-md p-10 py-20 relative z-10">

            <!-- Logo -->
            <div class="text-center mb-8">
                <h2 class="text-white text-4xl font-bold">HotelBooking</h2>
            </div>

            <div class="space-y-6 px-3">

                <!-- Email -->
                <div class="transform transition-all duration-300 focus-within:scale-105">
                    <label for="TB_Email" class="block text-sm font-medium text-white mb-2">Email</label>
                    <asp:TextBox 
                        ID="TB_Email"
                        runat="server"
                        TextMode="Email"
                        CssClass="w-full px-4 py-3 border text-white placeholder-zinc-300 bg-transparent border-gray-300 outline-none rounded-lg focus:border-white transition-all duration-300"
                        placeholder="user@example.com"
                        required="required" />
                </div>

                <!-- Password -->
                <div class="transform transition-all duration-300 focus-within:scale-105">
                    <label for="TB_Password" class="block text-sm font-medium text-white mb-2">Password</label>
                    <asp:TextBox 
                        ID="TB_Password"
                        runat="server"
                        TextMode="Password"
                        CssClass="w-full px-4 py-3 border text-white placeholder-zinc-300 bg-transparent border-gray-300 outline-none rounded-lg focus:border-white transition-all duration-300"
                        placeholder="••••••••"
                        required="required" />
                </div>

                <!-- Error Message -->
                <asp:Panel ID="PN_Error" runat="server" Visible="false"
                    CssClass="bg-red-500/50 text-white px-4 py-3 rounded-lg text-sm">
                    <asp:Label ID="LB_Error" runat="server" />
                </asp:Panel>

                <!-- Login Button -->
                <asp:Button
                    ID="BT_Login"
                    runat="server"
                    Text="Login"
                    OnClick="BT_Login_Click"
                    CssClass="w-full bg-white/20 border border-white text-white py-3 rounded-lg font-semibold transition-all duration-300 transform hover:scale-105 hover:shadow-lg hover:cursor-pointer disabled:opacity-20 disabled:cursor-not-allowed" />

            </div>

            <div class="mt-6 pt-6 border-t border-gray-200">
                <p class="text-xs text-white text-center">
                    Don't have an account?
                    <a href="register.aspx" class="text-sm underline">
                        Create one
                    </a>
                </p>
            </div>

        </div>

    </form>

</body>
</html>
