import { Component, signal, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { InventoryItem } from '../../../models/inventory.model';
import { AuthService } from '../../../auth/auth.service';
import { User } from '../../../models/user.model';
import { InventoryService } from '../../../services/inventory.service';
import { debounceTime, Subject } from 'rxjs';


@Component({
  selector: 'app-inventory',
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css',
})
export class Inventory {

  constructor(private cdr: ChangeDetectorRef) {}
  
  authService = inject(AuthService);
  inventtoryService = inject(InventoryService);

  ingredients?: InventoryItem;
  UserId?: number;
  isLoading = true;
  searchIngrediant: string = '';

  selectedCategory = signal('all');
  searchQuery = signal('');
  sortBy = signal('name');
  showFilters = signal(false);

  searchSubject = new Subject<string>();

  
  totalItems = 156;
  expiringCount = 7;
  lowStockCount = 12;
  totalValue = 245.80;


  categories = [
    { id: 'all', name: 'Tous', icon: '📦', count: 156, color: '#6B4F71' },
    { id: 'legumes', name: 'Légumes', icon: '🥕', count: 24, color: '#FF9F4B' },
    { id: 'fruits', name: 'Fruits', icon: '🍎', count: 18, color: '#FF6B8B' },
    { id: 'viandes', name: 'Viandes', icon: '🥩', count: 12, color: '#FF6B6B' },
    { id: 'poissons', name: 'Poissons', icon: '🐟', count: 8, color: '#4ECDC4' },
    { id: 'laitiers', name: 'Laitiers', icon: '🥛', count: 15, color: '#7ED7C1' },
    { id: 'epicerie', name: 'Épicerie', icon: '🥫', count: 32, color: '#C17B4D' },
    { id: 'epices', name: 'Épices', icon: '🌶️', count: 28, color: '#FFB347' },
    { id: 'surgeles', name: 'Surgelés', icon: '❄️', count: 7, color: '#51B46D' },
    { id: 'boulangerie', name: 'Boulangerie', icon: '🥖', count: 6, color: '#C17B4D' }
  ];


  ngOnInit(): void{   
      this.getStockByUserId(this.searchIngrediant); 
     this.searchSubject.pipe(
        debounceTime(200)).subscribe(value => {
        this.searchIngrediant = value;
        this.getStockByUserId(this.searchIngrediant);        
      });
  }

  onSearchChange() {
    this.searchSubject.next(this.searchIngrediant);
  }

  getUserInfo(): User | null{
    return this.authService.getUserId()
  }

  getStockByUserId(search: string){
     this.inventtoryService.getStock(search).subscribe({
      next : (data) => {
        this.ingredients = data;
        this.isLoading = false;
        this.cdr.detectChanges();
        console.log(data);
      },
      error : (error) => {
        console.log(error);
        this.isLoading = false;
      }
     })
  }


  addOneIngrediants(UserId: number, IngrediantId: number, data:any){
    this.inventtoryService.addOne(IngrediantId, data).subscribe({
      next : (succes)=>{
        alert('updated with success');
      },
      error: (error)=>{
        console.log(error);
      }
    })
  }



















  getStatusText(status: string): string {
    switch(status) {
      case 'good': return 'Bon';
      case 'expiring': return 'Expire bientôt';
      case 'expired': return 'Expiré';
      case 'low': return 'Stock faible';
      default: return '';
    }
  }

  getStatusIcon(status: string): string {
    switch(status) {
      case 'good': return '✅';
      case 'expiring': return '⚠️';
      case 'expired': return '❌';
      case 'low': return '📉';
      default: return '';
    }
  }

  getStatusColor(status: string): string {
    switch(status) {
      case 'good': return '#51B46D';
      case 'expiring': return '#FFB347';
      case 'expired': return '#FF6B6B';
      case 'low': return '#FF9F4B';
      default: return '#999';
    }
  }

  getDaysUntilExpiry(expiryDate: Date): number {
    const today = new Date();
    const expiry = new Date(expiryDate);

    const diff = expiry.getTime() - today.getTime();
    return Math.ceil(diff / 86400000);;
  }



}
