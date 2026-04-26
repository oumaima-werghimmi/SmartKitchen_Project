import { Component, inject, ChangeDetectorRef, OnInit, OnDestroy } from '@angular/core';
import { Recipe } from '../../../models/recipe.model';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { RecipeService } from '../../../services/recipe.service';
import { debounceTime, Subject, Subscription } from 'rxjs';
import { FilterRecipe } from '../../../models/FilterRecipe.model';
import { ToastModule } from 'primeng/toast';
import { ShopService } from '../../../services/shop.service';
import { ButtonModule } from 'primeng/button';
import { MessageService } from 'primeng/api';
import { RecipeWithMissing } from '../../../models/RecipeWithMissing.model';

@Component({
  selector: 'app-my-recipes',
  imports: [CommonModule, RouterModule, FormsModule, ButtonModule, ToastModule],
  templateUrl: './my-recipes.html',
  styleUrls: ['./my-recipes.css'],
  providers: [MessageService]
})
export class MyRecipes implements OnInit, OnDestroy {
  private cdr = inject(ChangeDetectorRef);
  private messageService = inject(MessageService);
  recipeService = inject(RecipeService);
  shopService = inject(ShopService);
  
  // Data properties
  recipes: RecipeWithMissing[] = [];
  searchQuery: string = '';
  showFilters: boolean = false;
  showMobileFilters: boolean = false;
  
  // Modal properties
  selectedRecipe: any = null;
  isModalOpen: boolean = false;
  parsedInstructions: any[] = [];
  totalSteps: number = 0;
  completedSteps: number = 0;
  activeTab: string = 'ingredients';
  
  // Pagination properties
  currentPage: number = 1;
  itemsPerPage: number = 9;
  
  // Filter properties
  filter: FilterRecipe = {
    Title: '',
    Category: '',
    Cuisine: '',
    Difficulty: '',
    MaxCalories: 0,
    MaxPreparationTime: 0
  };
  
  // Filter options
  categories: string[] = ['FastFood', 'HeavyFood'];
  cuisine: string[] = ['Tunisienne', 'Italienne', 'Francaise', 'Japonaise'];
  difficulty: string[] = ['Easy', 'Medium', 'Hard'];
  maxCalories: number[] = [300, 500, 700, 1000, 1500];
  maxPreparationtime: number[] = [10, 25, 30, 45, 60, 90];
  
  // Subjects and Subscriptions
  private searchSubject = new Subject<string>();
  private recipesSubscription?: Subscription;
  
  constructor() {
    // Setup search debounce
    this.searchSubject.pipe(debounceTime(300)).subscribe((value) => {
      this.filter.Title = value;
      this.currentPage = 1;
      this.getRecipes();
    });
  }
  
  ngOnInit(): void {
    this.getRecipes();
  }
  
  ngOnDestroy(): void {
    this.searchSubject.unsubscribe();
    if (this.recipesSubscription) {
      this.recipesSubscription.unsubscribe();
    }
  }
  
  // ========== RECIPE FETCHING ==========
  getRecipes(): void {
    this.recipesSubscription = this.recipeService.getRecipes(this.filter).subscribe({
      next: (data) => {
        this.recipes = data || [];
        this.currentPage = 1;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error fetching recipes:', error);
        this.recipes = [];
        this.cdr.detectChanges();
      }
    });
  }
  
  onSearch(): void {
    this.searchSubject.next(this.searchQuery);
  }
  
  // ========== PAGINATION ==========
  get paginatedRecipes(): RecipeWithMissing[] {
    if (!this.recipes || this.recipes.length === 0) return [];
    const start = (this.currentPage - 1) * this.itemsPerPage;
    const end = start + this.itemsPerPage;
    return this.recipes.slice(start, end);
  }
  
  get totalPages(): number {
    return Math.ceil((this.recipes?.length || 0) / this.itemsPerPage);
  }
  
  get visiblePages(): number[] {
    const pages: number[] = [];
    const maxVisible = 5;
    let start = Math.max(1, this.currentPage - Math.floor(maxVisible / 2));
    let end = Math.min(this.totalPages, start + maxVisible - 1);
    
    if (end - start + 1 < maxVisible) {
      start = Math.max(1, end - maxVisible + 1);
    }
    
    for (let i = start; i <= end; i++) {
      pages.push(i);
    }
    return pages;
  }
  
  get showEllipsisEnd(): boolean {
    if (this.visiblePages.length === 0) return false;
    return this.visiblePages[this.visiblePages.length - 1] < this.totalPages - 1;
  }
  
  goToPage(page: number): void {
    if (page >= 1 && page <= this.totalPages) {
      this.currentPage = page;
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  }
  
  // ========== STATISTICS ==========
  getAverageRating(): string {
    if (!this.recipes?.length) return '0';
    const avg = this.recipes.reduce((sum, r) => sum + (r.estimedcost || 0), 0) / this.recipes.length;
    return avg.toFixed(1);
  }
  
  getTotalCalories(): number {
    if (!this.recipes?.length) return 0;
    return this.recipes.reduce((sum, r) => sum + (r.calories || 0), 0);
  }
  
  getTotalRecipes(): number {
    return this.recipes?.length || 0;
  }
  
  // ========== FILTER METHODS ==========
  hasActiveFilters(): boolean {
    return !!(this.filter.Category || 
              this.filter.Difficulty || 
              this.filter.Cuisine || 
              this.filter.MaxCalories || 
              this.filter.MaxPreparationTime);
  }
  
  clearFilter(key: string): void {
    switch(key) {
      case 'Category':
        this.filter.Category = '';
        break;
      case 'Difficulty':
        this.filter.Difficulty = '';
        break;
      case 'Cuisine':
        this.filter.Cuisine = '';
        break;
      case 'MaxCalories':
        this.filter.MaxCalories = 0;
        break;
      case 'MaxPreparationTime':
        this.filter.MaxPreparationTime = 0;
        break;
    }
    this.currentPage = 1;
    this.getRecipes();
  }
  
  clearAllFilters(): void {
    this.filter = {
      Title: this.filter.Title, // Keep search text
      Category: '',
      Cuisine: '',
      Difficulty: '',
      MaxCalories: 0,
      MaxPreparationTime: 0
    };
    this.currentPage = 1;
    this.getRecipes();
  }
  
  selectCategory(category: string): void {
    this.filter.Category = this.filter.Category === category ? '' : category;
    this.currentPage = 1;
    this.getRecipes();
  }
  
  selectCuisine(cuisine: string): void {
    this.filter.Cuisine = this.filter.Cuisine === cuisine ? '' : cuisine;
    this.currentPage = 1;
    this.getRecipes();
  }
  
  selectDifficulty(diff: string): void {
    this.filter.Difficulty = this.filter.Difficulty === diff ? '' : diff;
    this.currentPage = 1;
    this.getRecipes();
  }
  
  selectCalories(cal: number): void {
    this.filter.MaxCalories = this.filter.MaxCalories === cal ? 0 : cal;
    this.currentPage = 1;
    this.getRecipes();
  }
  
  selectTime(time: number): void {
    this.filter.MaxPreparationTime = this.filter.MaxPreparationTime === time ? 0 : time;
    this.currentPage = 1;
    this.getRecipes();
  }
  
  // ========== UTILITY METHODS ==========
  truncateText(text: string, maxLength: number): string {
    if (!text) return '';
    if (text.length <= maxLength) return text;
    return text.substring(0, maxLength) + '...';
  }
  
  
  // ========== DIFFICULTY STYLES ==========
  getDifficultyColor(difficulty: string): string {
    const diffMap: Record<string, string> = {
      'Easy': '#66bb6a',
      'Facile': '#66bb6a',
      'Medium': '#ffa726',
      'Moyen': '#ffa726',
      'Hard': '#ef5350',
      'Difficile': '#ef5350'
    };
    return diffMap[difficulty] || '#66bb6a';
  }
  
  getDifficultyIcon(difficulty: string): string {
    const iconMap: Record<string, string> = {
      'Easy': '🌱',
      'Facile': '🌱',
      'Medium': '🍳',
      'Moyen': '🍳',
      'Hard': '🔥',
      'Difficile': '🔥'
    };
    return iconMap[difficulty] || '🌱';
  }
  
  // ========== MODAL METHODS ==========
  openRecipe(recipe: any): void {
    this.selectedRecipe = recipe;
    this.isModalOpen = true;
    this.activeTab = 'ingredients';
    this.parseInstructions();
    document.body.style.overflow = 'hidden';
  }
  
  closeModal(): void {
    this.isModalOpen = false;
    this.selectedRecipe = null;
    this.resetInstructions();
    document.body.style.overflow = '';
  }
  
  // ========== INSTRUCTIONS PARSING ==========
  extractSteps(instructionsString: string): { text: string; completed: boolean }[] {
    if (!instructionsString) return [];
    
    const steps: { text: string; completed: boolean }[] = [];
    
    // Method 1: Split by numbers followed by ) or . or -
    // Handles: "1) text", "2. text", "3- text", "4) text", "1.2 text"
    const stepMatches = instructionsString.match(/\d+[\)\.\-]\s*[^0-9]+?(?=\d+[\)\.\-]|$)/g);
    
    if (stepMatches && stepMatches.length > 0) {
      stepMatches.forEach(step => {
        // Remove the number and )/.//- and trim
        let cleanStep = step.replace(/^\d+[\)\.\-]\s*/, '').trim();
        if (cleanStep && cleanStep.length > 0) {
          steps.push({ text: cleanStep, completed: false });
        }
      });
    } 
    
    // Method 2: Split by new lines if numbered list not found
    if (steps.length === 0) {
      const lines = instructionsString.split(/\r?\n/);
      lines.forEach(line => {
        const cleanLine = line.trim();
        if (cleanLine && cleanLine.length > 0) {
          // Remove leading numbers if present
          const cleanText = cleanLine.replace(/^\d+[\)\.\-]\s*/, '');
          steps.push({ text: cleanText, completed: false });
        }
      });
    }
    
    // Method 3: Split by periods and exclamation marks as last resort
    if (steps.length === 0) {
      const sentences = instructionsString.split(/[.!?]\s+/);
      sentences.forEach(sentence => {
        const cleanSentence = sentence.trim();
        if (cleanSentence && cleanSentence.length > 0) {
          steps.push({ text: cleanSentence, completed: false });
        }
      });
    }
    
    return steps;
  }
  
  parseInstructions(): void {
    if (!this.selectedRecipe?.instructions) {
      this.parsedInstructions = [];
      this.totalSteps = 0;
      this.completedSteps = 0;
      return;
    }
    
    this.parsedInstructions = this.extractSteps(this.selectedRecipe.instructions);
    this.totalSteps = this.parsedInstructions.length;
    
    // Load saved progress from localStorage if available
    const savedProgress = localStorage.getItem(`recipe_progress_${this.selectedRecipe.id}`);
    if (savedProgress) {
      const completedIndices = JSON.parse(savedProgress);
      this.parsedInstructions.forEach((step, index) => {
        step.completed = completedIndices.includes(index);
      });
      this.completedSteps = this.parsedInstructions.filter(step => step.completed).length;
    } else {
      this.completedSteps = 0;
    }
  }
  
  toggleStep(index: number): void {
    if (this.parsedInstructions[index]) {
      this.parsedInstructions[index].completed = !this.parsedInstructions[index].completed;
      this.completedSteps = this.parsedInstructions.filter(step => step.completed).length;
      
      // Save progress to localStorage
      if (this.selectedRecipe) {
        const completedIndices = this.parsedInstructions
          .map((step, idx) => step.completed ? idx : -1)
          .filter(idx => idx !== -1);
        localStorage.setItem(`recipe_progress_${this.selectedRecipe.id}`, JSON.stringify(completedIndices));
      }
    }
  }
  
  resetInstructions(): void {
    this.parsedInstructions = [];
    this.completedSteps = 0;
    this.totalSteps = 0;
  }
  
  get completionPercentage(): number {
    if (this.totalSteps === 0) return 0;
    return (this.completedSteps / this.totalSteps) * 100;
  }
  




   // Ajouter un  ingrediant depuis la modal Button
  addMissingIngredientToPanier(ingreId: number, quantity: number, status: string){
    const shopinsert = [{
      ingrediantID : ingreId,
      status : status,
      quantity : quantity       
    }]

    this.shopService.addIngredientToShop(shopinsert).subscribe({
      next : (res : any)=>{
        this.messageService.add({ severity: 'success', summary: 'success', detail: res.message });
        this.closeModal();   
        this.cdr.detectChanges();     
      },
      error: (error: any)=>{
        this.messageService.add({ severity: 'error', summary: 'error', detail: error.message });
        this.closeModal(); 
      }
    })





  }

  toggleFavorite(recipe: any): void {
    recipe.isFavorite = !recipe.isFavorite;
    console.log('Favorite toggled:', recipe.id, recipe.isFavorite);
  }
  

  shareRecipe(recipe: any): void {
    if (navigator.share) {
      navigator.share({
        title: recipe.title,
        text: recipe.description,
        url: window.location.href
      }).catch(err => console.log('Error sharing:', err));
    } else {
      // Fallback - copy to clipboard
      navigator.clipboard.writeText(`${recipe.title}\n${recipe.description}`);
      alert('Lien copié dans le presse-papier !');
    }
  }
}