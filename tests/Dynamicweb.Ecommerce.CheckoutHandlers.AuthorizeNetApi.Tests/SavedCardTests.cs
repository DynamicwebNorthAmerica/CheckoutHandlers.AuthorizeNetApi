using Dynamicweb.Ecommerce.Orders.Gateways;
using Dynamicweb.Frontend;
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
        Assert.Equal("<p>error</p>", AuthorizeNetCheckoutHandler.ToSavedCardOutput(new ContentOutputResult { Content = "<p>error</p>" }));
    }

    [Fact]
    public void Missing_content_returns_an_empty_string()
    {
        Assert.Equal(string.Empty, AuthorizeNetCheckoutHandler.ToSavedCardOutput(new ContentOutputResult { Content = null! }));
    }

    [Fact]
    public void A_redirect_returns_no_markup()
    {
        Assert.Equal(string.Empty, AuthorizeNetCheckoutHandler.ToSavedCardOutput(new RedirectOutputResult { RedirectUrl = "/cart" }));
    }
}
