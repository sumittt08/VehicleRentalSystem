import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css'
})
export class AdminDashboardComponent implements OnInit {
  apiService = inject(ApiService);
  authService = inject(AuthService);

  // Tab State Management
  activeTab: string = 'bookings'; // 'bookings', 'add', 'vehicles', 'calculator'

  // Data Arrays
  bookings: any[] = [];
  vehicles: any[] = [];
  
  // Forms & Calculations
  newVehicle = { type: '', model: '', pricePerDay: 0 };
  message = '';
  
  // Analytics (Hackathon Plus Point!)
  totalRevenue: number = 0;
  totalBookings: number = 0;

  // Calculator State
  calcVehicleId: number = 0;
  calcDays: number = 1;
  calcTotal: number | null = null;

  ngOnInit() {
    this.loadBookings();
    this.loadVehicles();
  }

  switchTab(tabName: string) {
    this.activeTab = tabName;
    this.message = ''; // Clear any old messages
    if (tabName === 'vehicles' || tabName === 'calculator') {
      this.loadVehicles(); // Refresh vehicle data when these tabs open
    }
  }

  loadBookings() {
    this.apiService.getAllBookings().subscribe((res: any) => {
      this.bookings = res;
      this.totalBookings = this.bookings.length;
      this.totalRevenue = this.bookings.reduce((sum, b) => sum + b.totalCost, 0);
    });
  }

  loadVehicles() {
    this.apiService.getAvailableVehicles().subscribe((res: any) => {
      this.vehicles = res;
    });
  }

  addVehicle() {
    this.apiService.addVehicle(this.newVehicle).subscribe({
      next: (res: any) => {
        this.message = 'Vehicle added successfully!';
        this.newVehicle = { type: '', model: '', pricePerDay: 0 };
        this.loadVehicles();
      },
      error: (err) => this.message = 'Failed to add vehicle.'
    });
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