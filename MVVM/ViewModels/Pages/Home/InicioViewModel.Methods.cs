using Almacen_Sistema.MVVM.Models.Home;
using Almacen_Sistema.MVVM.Models.Movements.Inventory;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Almacen_Sistema.MVVM.ViewModels.Pages.Home
{
    public partial class InicioViewModel
    {
        public async Task LoadingInformatioModule()
        {
            IsLoading = true;
            var ProductsCountTask =  _productService.GetAllProductsAsync();
            var TotalInvestorTask = _homeService.GetValueInventory();
            var LowStocksTask = _inventoryService.GetInventoryRows();
            var ListMovementGraficTask = _homeMovementsService.GetRowMovementsGrafic();
            var TransactionTask = _transactionService.GetAllTransactionAsync();

            await Task.WhenAll(TotalInvestorTask, LowStocksTask,ListMovementGraficTask, TransactionTask);
            TotalProductsRegisted = ProductsCountTask.Count;
            ValueTotalInventory = TotalInvestorTask.Result;
            StockLows = CountStocksLow(LowStocksTask.Result);
            BuildMovementsChart(ListMovementGraficTask.Result);
            TransactionHistoryItems = TransactionTask.Result;
            IsLoading = false;
        }

        private int CountStocksLow(List<InventoryRow> inventories)
        {
            int lowStocks = 0;
            InventoryItems = inventories;
            if (inventories == null)
                return lowStocks;
            foreach(var lows in inventories)
            {
                if(lows.StateStock == StateStockInventory.Bajo)
                    lowStocks++;
            }
            return lowStocks;
        }

        private void BuildMovementsChart(List<RowMovementsGrafic>? movements)
        {
            if (movements == null || movements.Count == 0)
            {
                MovementSeries = Array.Empty<ISeries>();

                MovementXAxes =
                [
                    new Axis
                {
                    Labels = Array.Empty<string>()
                }
                ];

                MovementYAxes =
                [
                    new Axis
                {
                    MinLimit = 0
                }
                ];

                return;
            }

            var orderedMovements = movements
                .OrderByDescending(m => m.RegisterDate)
                .Take(7)
                .OrderBy(m => m.RegisterDate)
                .ToList();

            int[] tickets = orderedMovements
                .Select(m => m.Tickets)
                .ToArray();

            int[] outputs = orderedMovements
                .Select(m => m.Outputs)
                .ToArray();

            string[] dates = orderedMovements
                .Select(m => m.RegisterDate.ToString("dd/MM/yyyy"))
                .ToArray();

            MovementSeries =
            [
                new ColumnSeries<int>
            {
                Name = "Entradas",
                Values = tickets,
                Fill = new SolidColorPaint(SKColor.Parse("#1c4d8d")),
                Stroke = new SolidColorPaint(SKColor.Parse("#1c4d8d")) { StrokeThickness = 2 }
            },

            new ColumnSeries<int>
            {
                Name = "Salidas",
                Values = outputs,
                Fill = new SolidColorPaint(SKColor.Parse("#4988c4")),
                Stroke = new SolidColorPaint(SKColor.Parse("#4988c4")) { StrokeThickness = 2 }
            }
            ];

            MovementXAxes =
            [
                new Axis
            {
                Labels = dates,
                LabelsRotation = 0
            }
            ];

            MovementYAxes =
            [
                new Axis
            {
                MinLimit = 0
            }
            ];
        }
    }
}
