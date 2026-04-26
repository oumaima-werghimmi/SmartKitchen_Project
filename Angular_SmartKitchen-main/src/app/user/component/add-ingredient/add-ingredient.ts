import { Component, inject, ChangeDetectorRef, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { Ingredient } from '../../../models/ingrediant.model';
import { RecipeService } from '../../../services/recipe.service';
import { debounceTime, Subscription } from 'rxjs';
import { InventoryService } from '../../../services/inventory.service';
import { AuthService } from '../../../auth/auth.service';

@Component({
  selector: 'app-add-ingredient',
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './add-ingredient.html',
  styleUrls: ['./add-ingredient.css'],
})
export class AddIngredient implements OnInit, OnDestroy {
  private cdr = inject(ChangeDetectorRef);
  private fb = inject(FormBuilder);
  authService = inject(AuthService);
  recipeService = inject(RecipeService);
  stockService = inject(InventoryService);

  ingredientForm: FormGroup;
  UserId?: number | null;
  suggestedIngrediantID?: number | null;
  minDate: string = new Date().toISOString().split('T')[0];
  
  isLoading = false;
  showSuccess = false;
  showFailure = false;
  showDropdown = false;

  suggestions: Ingredient[] = [];
  private valueSubscription?: Subscription;

  constructor() {
    this.ingredientForm = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      quantity: [1, [Validators.required, Validators.min(0.1)]],
      expirations: ['', [Validators.required]]
    });
  }

  ngOnInit(): void {
    if (this.authService.currentUser()?.id) {
      this.UserId = this.authService.currentUser()?.id;
    }
    
    this.valueSubscription = this.ingredientForm.get('name')?.valueChanges.subscribe(value => {
      if (!value || value.trim().length === 0) {
        this.suggestions = [];
        this.showDropdown = false;
      }
    });
  }

  ngOnDestroy(): void {
    this.valueSubscription?.unsubscribe();
  }

  getAllIngrediants(search: string): void {
    if (!search?.trim()) {
      this.suggestions = [];
      return;
    }
    
    this.recipeService.getAllIngrediants(search).subscribe({
      next: (data) => {
        this.suggestions = data || [];
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error fetching ingredients:', error);
        this.suggestions = [];
      }
    });
  }

  inputSuggestions(): void {
    this.ingredientForm.get('name')?.valueChanges.pipe(
      debounceTime(300)
    ).subscribe(value => {
      if (value && value.trim().length > 0) {
        this.getAllIngrediants(value);
      } else {
        this.suggestions = [];
      }
    });
  }

  getSeggestionsItem(item: Ingredient): void {
    this.ingredientForm.get('name')?.setValue(item.name);
    this.suggestedIngrediantID = item.id;
    this.suggestions = [];
    this.showDropdown = false;
    
    setTimeout(() => {
      const quantityInput = document.querySelector('[formControlName="quantity"]');
      if (quantityInput) {
        (quantityInput as HTMLInputElement).focus();
      }
    }, 100);
  }

  onSubmit(): void {
    if (this.ingredientForm.invalid) {
      Object.keys(this.ingredientForm.controls).forEach(key => {
        const control = this.ingredientForm.get(key);
        control?.markAsTouched();
      });
      return;
    }

    this.isLoading = true;
    
    const addData = [{
      ingrediantID: this.suggestedIngrediantID,
      quantity: this.ingredientForm.get('quantity')?.value,
      expireDate: this.ingredientForm.get('expirations')?.value
    }];

    if (this.UserId) {
      this.stockService.addToStock(addData).subscribe({
        next: () => {
          this.isLoading = false;
          this.showSuccess = true;
          this.cdr.detectChanges();
          
          setTimeout(() => {
            this.showSuccess = false;
            this.resetForm();
          }, 3000);
        },
        error: (error) => {
          this.isLoading = false;
          this.showFailure = true;
          this.cdr.detectChanges();
          
          setTimeout(() => {
            this.showFailure = false;
          }, 3000);
          console.error('Error adding to stock:', error);
        }
      });
    }
  }

  private resetForm(): void {
    this.ingredientForm.reset({
      name: '',
      quantity: 1,
      expirations: ''
    });
    this.suggestedIngrediantID = null;
    this.suggestions = [];
  }
}