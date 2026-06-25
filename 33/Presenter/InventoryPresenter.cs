using System;
using System.Collections.Generic;

namespace _33.Presenter
{
    public class InventoryPresenter
    {
        private readonly Inventory _model;
        private readonly IInventoryView _view;

        public InventoryPresenter(Inventory model, IInventoryView view)
        {
            _model = model;
            _view = view;
        }

        public void OnViewLoaded()
        {
            RefreshView();
        }

        public void OnAddClicked()
        {
            string name = _view.GetItemName();
            int qty = _view.GetItemQuantity();

            if (string.IsNullOrWhiteSpace(name))
            {
                _view.ShowMessage("Введите название предмета.", "Ошибка");
                return;
            }

            bool success = _model.AddItem(name, qty);

            if (success)
            {
                RefreshView();
                _view.ClearInputs();
                _view.FocusNameInput();
            }
            else
            {
                _view.ShowMessage("Не удалось добавить предмет.", "Ошибка");
            }
        }

        public void OnRemoveClicked()
        {
        }

        public void RemoveItem(int index)
        {
            bool success = _model.RemoveItemAt(index);
            if (success)
            {
                RefreshView();
            }
            else
            {
                _view.ShowMessage("Ошибка при удалении предмета (неверный индекс).", "Ошибка");
            }
        }

        private void RefreshView()
        {
            var items = _model.GetAllItems();
            _view.ShowItems(items);
        }
    }
}
