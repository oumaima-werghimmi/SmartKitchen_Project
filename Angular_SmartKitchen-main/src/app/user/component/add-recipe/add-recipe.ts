import { Component, signal, inject, ChangeDetectorRef, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators, FormArray } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { RecipeService } from '../../../services/recipe.service';
import { Ingredient } from '../../../models/ingrediant.model';
import { debounceTime, Subject } from 'rxjs';

@Component({
  selector: 'app-add-recipe',
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './add-recipe.html',
  styleUrls: ['./add-recipe.css'],
})
export class AddRecipe implements OnInit {
  recipeService = inject(RecipeService);
  private fb = new FormBuilder();
  private cdr = inject(ChangeDetectorRef);

  recipeForm: FormGroup;
  suggestionsPerIngredient: Ingredient[][] = [[]];
  showDropdownPerIngredient: boolean[] = [false];
  private searchSubject = new Subject<{ term: string; index: number }>();

  currentStep = 1;
  isSubmitting = false;
  selectedImage = signal<string | null>(null);

  steps = [
    { number: 1, label: 'Étape 1', title: 'Informations' },
    { number: 2, label: 'Étape 2', title: 'Ingrédients' },
    { number: 3, label: 'Étape 3', title: 'Préparation' }
  ];

  categories = ['Entrée', 'Plat principal', 'Dessert', 'Apéritif', 'Petit-déjeuner'];
  cuisines = ['Tunisienne', 'Italienne', 'Japonaise', 'Française', 'Marocaine', 'Algérienne'];
  difficulties = ['Facile', 'Moyen', 'Difficile', 'Expert'];

  constructor() {
    this.recipeForm = this.fb.group({
      image: ['', [Validators.required]],
      title: ['', [Validators.required, Validators.minLength(3)]],
      description: ['', [Validators.required, Validators.minLength(10)]],
      instructions: ['', [Validators.required, Validators.minLength(30)]],
      category: ['', Validators.required],
      cuisine: ['', Validators.required],
      difficulty: ['', Validators.required],
      prepTime: [30, [Validators.required, Validators.min(1)]],
      calories: [0, [Validators.min(0)]],
      ingredients: this.fb.array([]),
      estimedprice: [0, [Validators.min(0)]]
    });

    this.addIngredient();

    this.searchSubject.pipe(debounceTime(300)).subscribe(({ term, index }) => {
      if (term && term.length >= 2) {
        this.getAllIngrediants(term, index);
      }
    });
  }

  ngOnInit() {
    // Auto-detect image from URL
    this.recipeForm.get('image')?.valueChanges.subscribe(url => {
      if (url && (url.startsWith('http') || url.startsWith('data:'))) {
        this.selectedImage.set(url);
      }
    });
  }

  get ingredients(): FormArray {
    return this.recipeForm.get('ingredients') as FormArray;
  }

  createIngredient(): FormGroup {
    return this.fb.group({
      name: ['', [Validators.required]],
      ingrediantId: [null],
      quantity: [0, [Validators.required, Validators.min(0.1)]]
    });
  }

  addIngredient() {
    this.ingredients.push(this.createIngredient());
    this.suggestionsPerIngredient.push([]);
    this.showDropdownPerIngredient.push(false);
  }

  removeIngredient(index: number) {
    if (this.ingredients.length > 1) {
      this.ingredients.removeAt(index);
      this.suggestionsPerIngredient.splice(index, 1);
      this.showDropdownPerIngredient.splice(index, 1);
    }
  }

  getAllIngrediants(search: string, index: number) {
    this.recipeService.getAllIngrediants(search).subscribe({
      next: (data) => {
        this.suggestionsPerIngredient[index] = data;
        this.showDropdownPerIngredient[index] = data.length > 0;
        this.cdr.detectChanges();
      },
      error: (error) => console.error(error)
    });
  }

  inputSuggestions(event: Event, index: number) {
    const input = event.target as HTMLInputElement;
    const searchTerm = input.value;
    
    if (searchTerm && searchTerm.length >= 2) {
      this.searchSubject.next({ term: searchTerm, index });
    } else if (searchTerm.length === 0) {
      this.suggestionsPerIngredient[index] = [];
      this.showDropdownPerIngredient[index] = false;
      const ingredientGroup = this.ingredients.at(index);
      ingredientGroup.get('ingrediantId')?.setValue(null);
    }
  }

  getSeggestionsItem(item: Ingredient, index: number) {
    const ingredientGroup = this.ingredients.at(index);
    ingredientGroup.get('name')?.setValue(item.name);
    ingredientGroup.get('ingrediantId')?.setValue(item.id);
    this.suggestionsPerIngredient[index] = [];
    this.showDropdownPerIngredient[index] = false;
  }

  hideDropdownWithDelay(index: number) {
    setTimeout(() => {
      this.showDropdownPerIngredient[index] = false;
    }, 200);
  }

  triggerImageUpload() {
    const fileInput = document.querySelector('#fileInput') as HTMLInputElement;
    fileInput?.click();
  }

  onImageSelected(event: Event) {
    const file = (event.target as HTMLInputElement).files?.[0];
    if (file) {
      const reader = new FileReader();
      reader.onload = () => {
        const imageUrl = reader.result as string;
        this.selectedImage.set(imageUrl);
        this.recipeForm.get('image')?.setValue(imageUrl);
      };
      reader.readAsDataURL(file);
    }
  }

  removeImage() {
    this.selectedImage.set(null);
    this.recipeForm.get('image')?.setValue('');
  }

  getDifficultyIcon(difficulty: string): string {
    const icons: Record<string, string> = {
      'Facile': '🌱',
      'Moyen': '🌿',
      'Difficile': '🔥',
      'Expert': '👑'
    };
    return icons[difficulty] || '⭐';
  }

  nextStep() {
    if (this.validateCurrentStep()) {
      this.currentStep++;
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  }

  prevStep() {
    if (this.currentStep > 1) {
      this.currentStep--;
      window.scrollTo({ top: 0, behavior: 'smooth' });
    }
  }

  validateCurrentStep(): boolean {
    switch (this.currentStep) {
      case 1:
        const isValid = (this.recipeForm.get('title')?.valid ?? false) &&
                       (this.recipeForm.get('image')?.valid ?? false) &&
                       (this.recipeForm.get('category')?.valid ?? false) &&
                       (this.recipeForm.get('difficulty')?.valid ?? false);
        if (!isValid) {
          this.markFieldsAsTouched(['title', 'image', 'category', 'difficulty']);
        }
        return isValid;
      case 2:
        let ingredientsValid = this.ingredients.length > 0;
        this.ingredients.controls.forEach(control => {
          if (control.invalid) {
            ingredientsValid = false;
            control.markAllAsTouched();
          }
        });
        return ingredientsValid;
      default:
        return true;
    }
  }

  markFieldsAsTouched(fields: string[]) {
    fields.forEach(field => {
      this.recipeForm.get(field)?.markAsTouched();
    });
  }

  onSubmit() {
    if (this.recipeForm.valid) {
      this.isSubmitting = true;
      
      const ingredientsData = this.ingredients.value.map((ing: any) => ({
        ingrediantId: ing.ingrediantId,
        quantity: ing.quantity
      }));
      
      const formData = {
        title: this.recipeForm.get('title')?.value,
        description: this.recipeForm.get('description')?.value,
        imagePath: this.recipeForm.get('image')?.value,
        categories: this.recipeForm.get('category')?.value,
        calories: this.recipeForm.get('calories')?.value,
        preparationTime: this.recipeForm.get('prepTime')?.value,
        instructions: this.recipeForm.get('instructions')?.value,
        difficulty: this.recipeForm.get('difficulty')?.value,
        cuisine: this.recipeForm.get('cuisine')?.value,
        estimedcost: this.recipeForm.get('estimedprice')?.value,
        ingredients: ingredientsData
      };
      
      this.recipeService.createRecipe(formData).subscribe({
        next: (response) => {
          console.log('Recipe created successfully', response);
          this.isSubmitting = false;
          // Show success message and redirect
          alert('Recette créée avec succès ! 🎉');
        },
        error: (error) => {
          console.error('Error creating recipe', error);
          this.isSubmitting = false;
          alert('Erreur lors de la création de la recette');
        }
      });
    } else {
      this.markFieldsAsTouched(['title', 'description', 'category', 'prepTime', 'instructions', 'estimedprice']);
    }
  }
}