
using System;
using System.Collections.Generic;
using ReservationSalles.Models;
using ReservationSalles.Services;
using ReservationSalles.ViewModels;

namespace ReservationSalles.Views;

[QueryProperty(nameof(ReservationId), "reservationId")]
public partial class ReservationPage : ContentPage
{
    private readonly ReservationViewModel _viewModel;
    private int _reservationId;

    public string ReservationId
    {
        set
        {
            if (int.TryParse(value, out int id))
            {
                _reservationId = id;
            }
        }
    }

    public ReservationPage()
    {
        InitializeComponent();

        _viewModel = new ReservationViewModel();
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_reservationId > 0)
        {
            await BaseReservations.Partage.Initialiser();

            List<Reservation> reservations =
                await BaseReservations.Partage.Lire();

            foreach (Reservation reservation in reservations)
            {
                if (reservation.Id == _reservationId)
                {
                    _viewModel.ChargerReservation(reservation);
                    break;
                }
            }
        }

        // Actualiser les plages horaires disponibles
        await _viewModel.ActualiserHoraires();
    }

    public void ChargerReservation(Reservation reservation)
    {
        _viewModel.ChargerReservation(reservation);
    }
}
