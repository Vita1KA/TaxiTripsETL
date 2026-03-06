## Handling Large Files 10GB+

Українською:
Якщо програма отримує великий файл, це не буде проблемою, оскільки дані обробляються батчами, тобто відбувається своєрідна пагінація.  
Крім того, вся обробка орієнтована на I/O, а не на CPU, що дозволяє ефективно працювати з великими обсягами даних без перевантаження пам’яті чи процесора.

English:
If the program receives a large file, it will not be an issue because data is processed in batches, effectively paginating the input.  
Additionally, all processing is I/O-bound rather than CPU-bound, allowing efficient handling of large datasets without overwhelming memory or the processor.