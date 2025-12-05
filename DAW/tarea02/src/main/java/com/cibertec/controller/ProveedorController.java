package com.cibertec.controller;

import java.util.List;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Page;
import org.springframework.data.domain.Pageable;
import org.springframework.http.HttpStatus;
import org.springframework.http.ResponseEntity;
import org.springframework.web.bind.annotation.CrossOrigin;
import org.springframework.web.bind.annotation.DeleteMapping;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PathVariable;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.PutMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.ResponseStatus;
import org.springframework.web.bind.annotation.RestController;

import com.cibertec.entity.ProveedorEntity;
import com.cibertec.service.ProveedorService;

@RestController
@RequestMapping("/api/proveedor")
@CrossOrigin(origins = "*")
public class ProveedorController {

    private final ProveedorService service;

    @Autowired

    public ProveedorController(ProveedorService service) {
        this.service = service;
    }

    @GetMapping
    public Page<ProveedorEntity> getAll(Pageable pageable) {
        return service.findAll(pageable);
    }

    @GetMapping("/{id}")
    public ResponseEntity<ProveedorEntity> getById(@PathVariable Integer id) {
        return service.findById(id)
                .map(ResponseEntity::ok)
                .orElse(ResponseEntity.notFound().build());
    }

    @PostMapping
    @ResponseStatus(HttpStatus.CREATED)
    public ProveedorEntity create(@RequestBody ProveedorEntity entity) {
        return service.saveOrUpdate(entity);
    }

    @DeleteMapping("/{id}")
    @ResponseStatus(HttpStatus.NO_CONTENT)
    public void delete(@PathVariable Integer id) {
        service.deleteById(id);
    }

    @PutMapping("/{id}")
    public ResponseEntity<ProveedorEntity> update(
            @PathVariable Integer id,
            @RequestBody ProveedorEntity entityDetails) {
        return service.findById(id)
                .map(existingEntity -> {
                    entityDetails.setBusinessEntityID(id);

                    ProveedorEntity updatedEntity = service.saveOrUpdate(entityDetails);

                    return ResponseEntity.ok(updatedEntity);
                })
                .orElse(ResponseEntity.notFound().build());
                }
}
