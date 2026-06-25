using RPG_Inventory;
using System;
using System.Collections.Generic;
using System.Text;

namespace _33.Presenter
{
    public interface IInventoryView
    {
        void ShowItems(List<Item> items);
        void ShowMessage(string message, string caption);
        string GetItemName();
        int GetItemQuantity();
        void ClearInputs();
        void FocusNameInput();
    }
}
