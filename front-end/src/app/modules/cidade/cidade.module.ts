import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';

import { CidadeRoutingModule } from './cidade-routing.module';
import { CidadeComponent } from './cidade.component';
import { CidadeListComponent } from './components/cidade-list/cidade-list.component';


@NgModule({
  declarations: [CidadeListComponent, CidadeComponent],
  imports: [
    CommonModule,
    CidadeRoutingModule,
    HttpClientModule
  ],
  exports: [CidadeListComponent]
})
export class CidadeModule { }
