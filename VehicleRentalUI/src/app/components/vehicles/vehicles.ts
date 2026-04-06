import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-vehicles',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './vehicles.html',
  styleUrl: './vehicles.css'
})
export class VehiclesComponent implements OnInit {
  apiService = inject(ApiService);
  authService = inject(AuthService);

  activeTab: string = 'available'; // 'available', 'history', 'calculator'
  
  vehicles: any[] = [];
  myBookings: any[] = [];
  
  bookingData = { vehicleId: 0, startDate: '', endDate: '' };
  message = '';
  isError = false;

  userName: string = 'Customer';

  // Calculator State
  calcVehicleId: number = 0;
  calcDays: number = 1;
  calcTotal: number | null = null;

  ngOnInit() {
    this.loadVehicles();
    this.loadMyBookings();

    // Fetch the name from local storage to display in the UI
    const userString = localStorage.getItem('user');
    if (userString) {
      const user = JSON.parse(userString);
      this.userName = user.fullName || 'Customer';
    }
  }

  switchTab(tab: string) {
    this.activeTab = tab;
    this.message = '';
    if (tab === 'history') this.loadMyBookings();
    if (tab === 'calculator') this.loadVehicles();
  }

  loadVehicles() {
    this.apiService.getAvailableVehicles().subscribe((res: any) => this.vehicles = res);
  }

  loadMyBookings() {
    const userString = localStorage.getItem('user');
    if (!userString) return;
    const user = JSON.parse(userString);
    
    this.apiService.getUserBookings(user.userId).subscribe((res: any) => {
      this.myBookings = res;
    });
  }

  selectVehicle(id: number) {
    this.bookingData.vehicleId = id;
    this.message = 'Vehicle selected! Please pick your dates below.';
    this.isError = false;
  }

  bookVehicle() {
    const userString = localStorage.getItem('user');
    if (!userString) return;
    const user = JSON.parse(userString);
    
    const payload = {
      userId: user.userId,
      vehicleId: this.bookingData.vehicleId,
      startDate: this.bookingData.startDate,
      endDate: this.bookingData.endDate
    };

    this.apiService.createBooking(payload).subscribe({
      next: (res: any) => {
        this.message = `Booking Confirmed! Total Cost: ₹${res.totalCost}`;
        this.isError = false;
        this.bookingData = { vehicleId: 0, startDate: '', endDate: '' }; // reset
        this.loadVehicles(); 
      },
      error: (err) => {
        this.message = err.error || 'Failed to book vehicle.';
        this.isError = true;
      }
    });
  }

  cancelBooking(id: number, currentCost: number) {
    const penalty = currentCost * 0.10;
    const confirmCancel = confirm(`WARNING: Cancelling this booking will incur a 10% penalty fee of ₹${penalty}. Do you wish to proceed?`);
    
    if (confirmCancel) {
      this.apiService.cancelBooking(id).subscribe({
        next: (res: any) => {
          this.message = `Booking cancelled. A penalty of ₹${res.penaltyCharged} was applied.`;
          this.isError = false;
          this.loadMyBookings(); // Refresh the table
        },
        error: (err) => {
          this.message = 'Error cancelling booking.';
          this.isError = true;
        }
      });
    }
  }

  calculateRent() {
    const selectedVehicle = this.vehicles.find(v => v.id == this.calcVehicleId);
    if (selectedVehicle && this.calcDays > 0) {
      this.calcTotal = selectedVehicle.pricePerDay * this.calcDays;
    } else {
      this.calcTotal = null;
    }
  }

  logout() {
    this.authService.logout();
  }
}