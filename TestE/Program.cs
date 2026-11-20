using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using TamirExpressModel;
using ApiInterface;

namespace TestE
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //ApiService apiService = new();
            //int id;
            // ==================== CATEGORIES ====================
            //CategoryList categories = await apiService.GetAllCategories();
            //foreach (Category c in categories)
            //{
            //    await Console.Out.WriteLineAsync(c.Categ);
            //}
            //Console.WriteLine(categories.Count);
            //id = categories.Last().Id;
            //await apiService.DeleteACategory(id);
            //categories = await apiService.GetAllCategories();
            //Console.WriteLine(categories.Count);
            //Category c = new Category() { Categ = "Weapons" };
            //await apiService.InsertACategory(c);
            //Category mycateg = categories.Last();
            //mycateg.Categ = "Accessories";
            //await apiService.UpdateACategory(mycateg);
            // ==================== PURCHASES ====================
            //PurchaseList purchases = await apiService.GetAllPurchases();
            //foreach (Purchase p in purchases)
            //{
            //    Console.WriteLine(p.Id);
            //}

            //Console.WriteLine(purchases.Count);
            //id = purchases.Last().Id;
            //await apiService.DeleteAPurchase(id);
            //purchases = await apiService.GetAllPurchases();
            //Console.WriteLine(purchases.Count);

            //Purchase purchase = purchases.First();
            //await apiService.InsertAPurchase(purchase);
            //purchases = await apiService.GetAllPurchases();
            //Purchase myPurchase = purchases.Last();
            //await apiService.UpdateAPurchase(myPurchase);
            //// ==================== PERSONS ====================

            //PersonList persons = await apiService.GetAllPersons();

            //foreach (Person p in persons)
            //{
            //    Console.WriteLine(p.Id);
            //}
            //Console.WriteLine(persons.Count);

            //id = persons.Last().Id;
            //await apiService.DeleteAPerson(id);
            //persons = await apiService.GetAllPersons();
            //Console.WriteLine(persons.Count);

            //Person person = new Person();
            //await apiService.InsertAPerson(person);
            //persons = await apiService.GetAllPersons();

            //Person myPerson = persons.Last();
            //await apiService.UpdateAPerson(myPerson);


            //// ==================== PURCHASE DETAILS ====================

            //PurDetailsList purDetails = await apiService.GetAllPurDetails();

            //foreach (PurDetails p in purDetails)
            //{
            //    Console.WriteLine(p.Id);
            //}
            //Console.WriteLine(purDetails.Count);

            //id = purDetails.Last().Id;
            //await apiService.DeleteAPurDetails(id);
            //purDetails = await apiService.GetAllPurDetails();
            //Console.WriteLine(purDetails.Count);

            //PurDetails purDetail = new PurDetails();
            //await apiService.InsertAPurDetails(purDetail);
            //purDetails = await apiService.GetAllPurDetails();

            //PurDetails myPurDetail = purDetails.Last();
            //await apiService.UpdateAPurDetails(myPurDetail);


            //// ==================== ITEMS ====================

            //ItemList items = await apiService.GetAllItems();

            //foreach (Item i in items)
            //{
            //    Console.WriteLine(i.Id);
            //}
            //Console.WriteLine(items.Count);

            //id = items.Last().Id;
            //await apiService.DeleteAItem(id);
            //items = await apiService.GetAllItems();
            //Console.WriteLine(items.Count);

            //Item item = new Item();
            //await apiService.InsertAItem(item);
            //items = await apiService.GetAllItems();

            //Item myItem = items.Last();
            //await apiService.UpdateAItem(myItem);


            //// ==================== BUYERS ====================

            //BuyerList buyers = await apiService.GetAllBuyers();

            //foreach (Buyer b in buyers)
            //{
            //    Console.WriteLine(b.Id);
            //}
            //Console.WriteLine(buyers.Count);

            //id = buyers.Last().Id;
            //await apiService.DeleteABuyer(id);
            //buyers = await apiService.GetAllBuyers();
            //Console.WriteLine(buyers.Count);

            //Buyer buyer = new Buyer();
            //await apiService.InsertABuyer(buyer);
            //buyers = await apiService.GetAllBuyers();

            //Buyer myBuyer = buyers.Last();
            //await apiService.UpdateABuyer(myBuyer);


            //// ==================== SELLERS ====================

            //SellerList sellers = await apiService.GetAllSellers();

            //foreach (Seller s in sellers)
            //{
            //    Console.WriteLine(s.Id);
            //}
            //Console.WriteLine(sellers.Count);

            //id = sellers.Last().Id;
            //await apiService.DeleteASeller(id);
            //sellers = await apiService.GetAllSellers();
            //Console.WriteLine(sellers.Count);

            //Seller seller = new Seller();
            //await apiService.InsertASeller(seller);
            //sellers = await apiService.GetAllSellers();

            //Seller mySeller = sellers.Last();
            //await apiService.UpdateASeller(mySeller);


            //// ==================== IMAGES FOR ITEMS ====================

            //ImagesForItemList images = await apiService.GetAllImageForItems();

            //foreach (ImagesForItem i in images)
            //{
            //    Console.WriteLine(i.Id);
            //}
            //Console.WriteLine(images.Count);

            //id = images.Last().Id;
            //await apiService.DeleteAImageForItem(id);
            //images = await apiService.GetAllImageForItems();
            //Console.WriteLine(images.Count);

            //ImagesForItem image = new ImagesForItem();
            //await apiService.InsertAImageForItem(image);
            //images = await apiService.GetAllImageForItems();

            //ImagesForItem myImage = images.Last();
            //await apiService.UpdateAImageForItem(myImage);
        }
    }
}
