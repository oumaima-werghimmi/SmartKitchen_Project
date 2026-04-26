import { Component, inject, signal, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { ShoppingItem, Store } from '../../../models/shopping.model';
import { ShopService } from '../../../services/shop.service';
import { ShopDto } from '../../../models/ShopDTOs.model';
import html2canvas from 'html2canvas';
import jspdf from 'jspdf';

export interface ShopIngreOutPut {
  id: number;
  icons: string;
  name: string;
  estimedPrice: number;
  unit: string;
  category: string;
  quantity: number;
  status: string;
  createdAt: Date;
}

@Component({
  selector: 'app-shopping-list',
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './shopping-list.html',
  styleUrl: './shopping-list.css',
})
export class ShoppingList {

  private cdr = inject(ChangeDetectorRef);
  ShopService = inject(ShopService);

  // Signals
  selectedStore = signal('all');
  selectedCategory = signal('all');
  searchQuery = signal('');
  showCompleted = signal(true);
  editMode = signal(false);
  showAddForm = signal(false);

  // Data
  shoppingItems?: ShopDto[];
  filteredItems: any[] = []; // Will hold flattened ingredients

  // New item form
  newItem: any = {
    name: '',
    quantity: 1,
    unit: 'pièce',
    category: 'Épicerie',
    estimedPrice: 0,
    urgent: false,
    icons: '📦'
  };

  ngOnInit(): void {
    this.getIngredientsInShop();
  }

  // Get all items from API
  getIngredientsInShop() {
    this.ShopService.getAll().subscribe({
      next: (res) => {
        this.shoppingItems = res;
        console.log(this.shoppingItems);
        this.filterItems();
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.log(err);
        this.loadSampleData();
      }
    });
  }

  // Load sample data if API fails
  loadSampleData() {
    const sampleShop: ShopDto = {
      id: 1,
      username: 'Weekend List',
      ingrediants: [
        {
          id: 1,
          name: 'Banana',
          quantity: 500,
          unit: 'g',
          category: 'Fruits',
          estimedPrice: 3.50,
          icons: '🍌',
          status: 'pending',
          createdAt: new Date()
        },
        {
          id: 2,
          name: 'Apple',
          quantity: 1,
          unit: 'kg',
          category: 'Fruits',
          estimedPrice: 4.00,
          icons: '🍎',
          status: 'pending',
          createdAt: new Date()
        },
        {
          id: 3,
          name: 'Strawberry',
          quantity: 1.5,
          unit: 'kg',
          category: 'Fruits',
          estimedPrice: 6.00,
          icons: '🍓',
          status: 'pending',
          createdAt: new Date()
        }
      ]
    };
    
    this.shoppingItems = [sampleShop];
    this.filterItems();
    this.cdr.detectChanges();
  }

  // Filter items based on search, category, and completed status
  filterItems() {
    if (!this.shoppingItems) {
      this.filteredItems = [];
      return;
    }

    let allItems: any[] = [];
    
    // Flatten all ingredients from all shops
    this.shoppingItems.forEach(shop => {
      if (shop.ingrediants && shop.ingrediants.length > 0) {
        shop.ingrediants.forEach((item: any) => {
          allItems.push({
            ...item,
            shopId: shop.id,
            shopName: shop.username,
            checked: item.status === 'completed' // Map status to checked
          });
        });
      }
    });

    // Apply filters
    let filtered = [...allItems];

    // Filter by search query
    const query = this.searchQuery().toLowerCase();
    if (query) {
      filtered = filtered.filter(item => 
        item.name?.toLowerCase().includes(query)
      );
    }

    // Filter by category
    if (this.selectedCategory() !== 'all') {
      filtered = filtered.filter(item => 
        item.category === this.selectedCategory()
      );
    }

    // Filter by completed status
    if (!this.showCompleted()) {
      filtered = filtered.filter(item => !item.checked);
    }

    this.filteredItems = filtered;
    this.cdr.detectChanges();
  }

  // Get total number of items (not completed)
  getTotalItems(): number {
    if (!this.filteredItems) return 0;
    return this.filteredItems.filter(item => !item.checked).length;
  }

  // Get total price of all items
  getTotalPrice(): number {
    if (!this.filteredItems) return 0;
    return this.filteredItems.reduce((sum, item) => sum + (item.estimedPrice || 0), 0);
  }

  // Get number of completed items
  getCompletedItems(): number {
    if (!this.filteredItems) return 0;
    return this.filteredItems.filter(item => item.checked).length;
  }

  // Get progress percentage
  getProgressPercentage(): number {
    if (!this.filteredItems || this.filteredItems.length === 0) return 0;
    return (this.getCompletedItems() / this.filteredItems.length) * 100;
  }

  // Get category icon
  getCategoryIcon(category: string): string {
    const icons: {[key: string]: string} = {
      'Fruits': '🍎',
      'Légumes': '🥬',
      'Produits laitiers': '🥛',
      'Viande': '🥩',
      'Poisson': '🐟',
      'Épicerie': '📦',
      'Boissons': '🥤',
      'Autre': '📦'
    };
    return icons[category] || "item.icons" || '📦';
  }

  // Get category color
  getCategoryColor(category: string): string {
    const colors: {[key: string]: string} = {
      'Fruits': '#ff6b6b20',
      'Légumes': '#51cf6620',
      'Produits laitiers': '#4dabf720',
      'Viande': '#ff922b20',
      'Poisson': '#339af020',
      'Épicerie': '#868e9620',
      'Boissons': '#20c99720'
    };
    return colors[category] || '#868e9620';
  }

  // Toggle item completed status
  toggleItem(item: any): void {
    item.checked = !item.checked;
    // Update status in original data
    if (this.shoppingItems) {
      this.shoppingItems.forEach(shop => {
        if (shop.ingrediants) {
          const originalItem = shop.ingrediants.find((i: any) => i.id === item.id);
          if (originalItem) {
            originalItem.status = item.checked ? 'completed' : 'pending';
          }
        }
      });
    }
    this.filterItems();
  }

  // Toggle urgent status
  toggleUrgent(item: any): void {
    item.urgent = !item.urgent;
    this.filterItems();
  }

  // Add new item
  addItem(): void {
    if (!this.newItem.name?.trim()) {
      alert('Veuillez entrer un nom d\'article!');
      return;
    }

    // Create new ingredient
    const newIngredient = {
      id: Date.now(),
      name: this.newItem.name,
      quantity: this.newItem.quantity,
      unit: this.newItem.unit,
      category: this.newItem.category,
      estimedPrice: this.newItem.estimedPrice,
      icons: this.getCategoryIcon(this.newItem.category),
      status: 'pending',
      createdAt: new Date()
    };

    // Add to first shop or create new shop
    if (this.shoppingItems && this.shoppingItems.length > 0) {
      if (!this.shoppingItems[0].ingrediants) {
        this.shoppingItems[0].ingrediants = [];
      }
      this.shoppingItems[0].ingrediants.push(newIngredient);
    } else {
      // Create new shop if none exists
      this.shoppingItems = [{
        id: Date.now(),
        username: 'Ma Liste',
        ingrediants: [newIngredient]
      }];
    }

    // Reset form
    this.newItem = {
      name: '',
      quantity: 1,
      unit: 'pièce',
      category: 'Épicerie',
      estimedPrice: 0,
      urgent: false,
      icons: '📦'
    };

    this.showAddForm.set(false);
    this.filterItems();
    this.cdr.detectChanges();
  }

  // Delete an item
  deleteItem(itemId: number): void {
    if (confirm('Êtes-vous sûr de vouloir supprimer cet article?')) {
      if (this.shoppingItems) {
        this.shoppingItems.forEach(shop => {
          if (shop.ingrediants) {
            shop.ingrediants = shop.ingrediants.filter((item: any) => item.id !== itemId);
          }
        });
      }
      this.filterItems();
      this.cdr.detectChanges();
    }
  }

  // Increase quantity
  increaseQuantity(item: any): void {
    item.quantity = (parseFloat(item.quantity) || 0) + 0.5;
    this.filterItems();
  }

  // Decrease quantity
  decreaseQuantity(item: any): void {
    if (item.quantity > 0.1) {
      item.quantity = (parseFloat(item.quantity) || 0) - 0.5;
      this.filterItems();
    }
  }

  // Toggle edit mode
  toggleEditMode(): void {
    this.editMode.set(!this.editMode());
  }

  // Toggle add form
  toggleAddForm(): void {
    this.showAddForm.set(!this.showAddForm());
  }

  // Clear all items
  clearAllItems(): void {
    if (confirm('Êtes-vous sûr de vouloir effacer tous les articles?')) {
      if (this.shoppingItems) {
        this.shoppingItems.forEach(shop => {
          if (shop.ingrediants) {
            shop.ingrediants = [];
          }
        });
      }
      this.filterItems();
      this.cdr.detectChanges();
    }
  }

  // Duplicate current list
  duplicateList(): void {
    if (!this.shoppingItems) return;
    
    const newShops = this.shoppingItems.map(shop => ({
      ...shop,
      id: Date.now() + Math.random(),
      ingrediants: shop.ingrediants?.map((item: any) => ({
        ...item,
        id: Date.now() + Math.random(),
        status: 'pending'
      }))
    }));
    
    this.shoppingItems = [...this.shoppingItems, ...newShops];
    this.filterItems();
    this.cdr.detectChanges();
    
    alert('Liste dupliquée avec succès!');
  }

  // Share list
  shareList(): void {
    const items = this.filteredItems.map(item => 
      `${item.name} - ${item.quantity} ${item.unit} - ${item.estimedPrice ? item.estimedPrice + '€' : 'Prix non défini'}`
    ).join('\n');
    
    const shareText = `🛒 Ma Liste de Courses\n\n${items}\n\n📦 Total: ${this.getTotalItems()} articles\n💰 Total Prix: ${this.getTotalPrice()}€`;
    
    if (navigator.share) {
      navigator.share({
        title: 'Ma Liste de Courses',
        text: shareText
      }).catch(() => {
        this.copyToClipboard(shareText);
      });
    } else {
      this.copyToClipboard(shareText);
    }
  }

  // Copy to clipboard
  copyToClipboard(text: string): void {
    navigator.clipboard.writeText(text);
    alert('Liste copiée dans le presse-papier!');
  }

  // Export to PDF
  async exportToPDF(): Promise<void> {
    const element = document.querySelector('.shopping-container') as HTMLElement;
    if (!element) {
      alert('Impossible de générer le PDF');
      return;
    }

    const originalCursor = document.body.style.cursor;
    document.body.style.cursor = 'wait';

    try {
      const canvas = await html2canvas(element, {
        logging: false,
        useCORS: true
      });

      const imgData = canvas.toDataURL('image/png');
      const pdf = new jspdf({
        orientation: 'portrait',
        unit: 'mm',
        format: 'a4'
      });

      const imgWidth = 210;
      const pageHeight = 297;
      const imgHeight = (canvas.height * imgWidth) / canvas.width;
      let heightLeft = imgHeight;
      let position = 0;

      pdf.addImage(imgData, 'PNG', 0, position, imgWidth, imgHeight);
      heightLeft -= pageHeight;

      while (heightLeft >= 0) {
        position = heightLeft - imgHeight;
        pdf.addPage();
        pdf.addImage(imgData, 'PNG', 0, position, imgWidth, imgHeight);
        heightLeft -= pageHeight;
      }

      pdf.save('shopping-list.pdf');
    } catch (error) {
      console.error('PDF generation error:', error);
      alert('Erreur lors de la génération du PDF');
    } finally {
      document.body.style.cursor = originalCursor;
    }
  }

  // Checkout
  checkout(): void {
    const total = this.getTotalPrice();
    const items = this.getTotalItems();
    alert(`✅ Commande validée!\n\nTotal: ${items} articles\nMontant: ${total}€\nMerci pour vos achats!`);
  }

  // Update category filter
  updateCategory(category: string): void {
    this.selectedCategory.set(category);
    this.filterItems();
  }

  // Update search query
  updateSearch(query: string): void {
    this.searchQuery.set(query);
    this.filterItems();
  }

  // Toggle show completed
  toggleShowCompleted(): void {
    this.showCompleted.set(!this.showCompleted());
    this.filterItems();
  }
}