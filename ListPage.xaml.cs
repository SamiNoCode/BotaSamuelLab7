namespace BotaSamuelLab7;
using BotaSamuelLab7.Models;
using System;
using Microsoft.Maui.Controls;
public partial class ListPage : ContentPage
{
	public ListPage()
	{
        InitializeComponent();
    }

    async void OnChooseButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ProductPage((ShopList)
       this.BindingContext)
        {
            BindingContext = new Product()
        });

    }

    async void OnSaveButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        slist.Date = DateTime.UtcNow;
        
        // Save selected shop to shopping list
        Shop selectedShop = (ShopPicker.SelectedItem as Shop);
        slist.ShopID = selectedShop.ID;
        
        await App.Database.SaveShopListAsync(slist);
        await Navigation.PopAsync();
    }
    async void OnDeleteButtonClicked(object sender, EventArgs e)
    {
        var slist = (ShopList)BindingContext;
        await App.Database.DeleteShopListAsync(slist);
        await Navigation.PopAsync();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var shopl = (ShopList)BindingContext;

        // Populate ShopPicker with shops from database
        var items = await App.Database.GetShopsAsync();
        ShopPicker.ItemsSource = (System.Collections.IList)items;
        ShopPicker.ItemDisplayBinding = new Binding("ShopDetails");

        listView.ItemsSource = await App.Database.GetListProductsAsync(shopl.ID);
    }
    async void OnDeleteItemButtonClicked(object sender, EventArgs e)
    {
        var selectedProduct = listView.SelectedItem as Product;
        if (selectedProduct == null)
        {
            await DisplayAlert("Error", "Please select a product to delete", "OK");
            return;
        }

        var slist = (ShopList)BindingContext;
        
        // Delete the ListProduct association (not the Product itself)
        var listProduct = await App.Database.GetListProductAsync(slist.ID, selectedProduct.ID);
        if (listProduct != null)
        {
            await App.Database.DeleteListProductAsync(listProduct);
            listView.ItemsSource = await App.Database.GetListProductsAsync(slist.ID);
        }
    }
}