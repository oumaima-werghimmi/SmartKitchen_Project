import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RecentRecipes } from './recent-recipes';

describe('RecentRecipes', () => {
  let component: RecentRecipes;
  let fixture: ComponentFixture<RecentRecipes>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RecentRecipes]
    })
    .compileComponents();

    fixture = TestBed.createComponent(RecentRecipes);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
