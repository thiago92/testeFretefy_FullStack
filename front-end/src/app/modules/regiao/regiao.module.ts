import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RegiaoComponent } from './regiao.component';
import { RegiaoRoutingModule } from './regiao.routing';
import { RegiaoListComponent } from './components/regiao-list/regiao-list.component';
import { ConfirmModalComponent } from './components/confirm-modal/confirm-modal.component';
import { RegiaoModalComponent } from './components/regiao-modal/regiao-modal.component';
import { ReactiveFormsModule } from '@angular/forms';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { CidadesModalComponent } from './components/cidade-modal/cidades-modal.component';

@NgModule({
  imports: [
    CommonModule,
    RegiaoRoutingModule,
    ReactiveFormsModule,
    NgbModule
  ],
  declarations: [
    RegiaoComponent, 
    RegiaoListComponent, 
    ConfirmModalComponent, 
    RegiaoModalComponent,
    CidadesModalComponent 
  ],
  exports: [RegiaoComponent]
})
export class RegiaoModule { }
