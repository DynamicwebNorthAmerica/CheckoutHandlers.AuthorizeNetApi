using Dynamicweb.Ecommerce.Orders.Gateways;
using Dynamicweb.Environment;
using Dynamicweb.Frontend;
using System;
using System.IO;
using Xunit;

namespace Dynamicweb.Ecommerce.CheckoutHandlers.AuthorizeNetApi.Tests;

/// <summary>
/// Saved-card checkout. The DW10 cart calls only <see cref="ISavedCard.UseSavedCard"/> and renders the string it returns.
/// A handler that implements only <see cref="ISavedCardAction"/> passes the "saved card supported" check, gets an empty
/// string back from the platform and never charges the card.
/// </summary>
public class SavedCardTests
{
    [Fact]
    public void The_handler_implements_the_saved_card_interface_the_cart_calls()
    {
        Assert.True(typeof(ISavedCard).IsAssignableFrom(typeof(AuthorizeNetCheckoutHandler)));
    }

    [Fact]
    public void Content_is_returned_as_markup()
    {
        Assert.Equal("<p>error</p>", AuthorizeNetCheckoutHandler.ToSavedCardOutput(new ContentOutputResult { Content = "<p>error</p>" }, new FakeResponse()));
    }

    [Fact]
    public void Missing_content_returns_an_empty_string()
    {
        Assert.Equal(string.Empty, AuthorizeNetCheckoutHandler.ToSavedCardOutput(new ContentOutputResult { Content = null! }, new FakeResponse()));
    }

    [Fact]
    public void A_redirect_is_issued_on_the_response_and_returns_no_markup()
    {
        var response = new FakeResponse();

        string output = AuthorizeNetCheckoutHandler.ToSavedCardOutput(new RedirectOutputResult { RedirectUrl = "/cart" }, response);

        Assert.Equal(string.Empty, output);
        Assert.Equal("/cart", response.RedirectedTo);
    }

    [Fact]
    public void Without_a_response_a_redirect_renders_a_link_to_its_target()
    {
        string output = AuthorizeNetCheckoutHandler.ToSavedCardOutput(new RedirectOutputResult { RedirectUrl = "/receipt?a=1&b=2" }, null);

        Assert.Equal("<a href=\"/receipt?a=1&amp;b=2\">Continue</a>", output);
    }

    /// <summary>
    /// Records the redirect. The handler uses no other member, so the rest throw.
    /// </summary>
    private sealed class FakeResponse : IResponse
    {
        public string? RedirectedTo { get; private set; }

        public void Redirect(string url) => RedirectedTo = url;
        public void Redirect(string url, bool endResponse) => RedirectedTo = url;
        public bool IsValid() => true;

        public string ContentType { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
#pragma warning disable CS0618 // IResponse still declares the obsolete cookie collection
        public ICookieCollection Cookies => throw new NotSupportedException();
#pragma warning restore CS0618
        public int Expires { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public bool IsClientConnected => throw new NotSupportedException();
        public Stream OutputStream => throw new NotSupportedException();
        public string Status { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public int StatusCode { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public string StatusDescription { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }
        public void AddHeader(string name, string value) => throw new NotSupportedException();
        public void BinaryWrite(byte[] buffer) => throw new NotSupportedException();
        public void Clear() => throw new NotSupportedException();
        public void ClearHeaders() => throw new NotSupportedException();
        public void End() => throw new NotSupportedException();
        public void Flush() => throw new NotSupportedException();
        public void SetCookie(Cookie cookie) => throw new NotSupportedException();
        public void AddCookie(Cookie cookie) => throw new NotSupportedException();
        public void RemoveCookie(string name) => throw new NotSupportedException();
        public void Write(string s) => throw new NotSupportedException();
        public void Write(object obj) => throw new NotSupportedException();
        public void Write(char ch) => throw new NotSupportedException();
        public void Write(char[] buffer, int index, int count) => throw new NotSupportedException();
    }
}
